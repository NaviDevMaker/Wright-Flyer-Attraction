using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using WrightFliyer.OutoGame;
using UnityEngine.InputSystem;

/// <summary>
/// シーン遷移管理クラス。フェードイン/アウトしながら安全にシーン遷移する
/// </summary>
public enum SceneNames
{ 
    StartScene,
    FirstFlyScene,
    FirstExperimentScene,
    CrashScene,
    SucessScene1,
    SecondExperimentScene,
    LastNightScene,
    LastFlightScene
}

public class SceneTransitioner : SingletonMonoBehaviour<SceneTransitioner>
{
    /// <summary>
    /// シーン遷移を行う。フェードイン後にシーンロード・完了後フェードアウト
    /// </summary>
    /// <param name="sceneName">遷移先シーン名</param>
    /// <param name="fadeDuration">フェード時間(秒)</param>
    /// 
    private void Update()
    {
        if (Keyboard.current.shiftKey.wasPressedThisFrame) TransitionAsync(SceneNames.StartScene).Forget();

    }
    public async UniTask TransitionAsync(SceneNames sceneName)
    {
        await Fade.instance.FadeOutAsync();

        Scene previous = SceneManager.GetActiveScene();
        string nextName = sceneName.ToString();
        if (previous.name == nextName)
        {
            await Fade.instance.FadeInAsync();
            return;
        }

        if (previous.IsValid() && previous.isLoaded && !IsPersistentScene(previous))
        {
            await ReleaseSceneInteraction(previous);
        }

        if (TryGetPersistentScene(out Scene holder))
        {
            SceneManager.SetActiveScene(holder);
        }

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(nextName, LoadSceneMode.Additive);
        if (loadOp == null)
        {
            Debug.LogWarning($"[SceneTransitioner] {nextName} を読み込めません。");
            await Fade.instance.FadeInAsync();
            return;
        }

        while (!loadOp.isDone)
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
        }

        Scene next = SceneManager.GetSceneByName(nextName);
        if (next.IsValid() && next.isLoaded)
        {
            KeepInteractionManager(previous, next);
            SceneManager.SetActiveScene(next);
        }

        if (previous.IsValid() && previous.isLoaded && !IsPersistentScene(previous))
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(previous);
            while (unloadOp != null && !unloadOp.isDone)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
        }

        await ShowControllers(next);
        await Fade.instance.FadeInAsync();
    }

    static async UniTask ReleaseSceneInteraction(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            XROrigin[] origins = roots[i].GetComponentsInChildren<XROrigin>(true);
            for (int j = 0; j < origins.Length; j++)
            {
                if (origins[j] != null)
                {
                    origins[j].gameObject.SetActive(false);
                }
            }
        }

        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        await UniTask.Yield(PlayerLoopTiming.Update);

        roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            XROrigin[] origins = roots[i].GetComponentsInChildren<XROrigin>(true);
            for (int j = 0; j < origins.Length; j++)
            {
                if (origins[j] != null)
                {
                    Object.Destroy(origins[j].gameObject);
                }
            }

            XRInteractionManager[] managers = roots[i].GetComponentsInChildren<XRInteractionManager>(true);
            for (int j = 0; j < managers.Length; j++)
            {
                if (managers[j] != null)
                {
                    Object.Destroy(managers[j].gameObject);
                }
            }
        }

        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        await UniTask.Yield(PlayerLoopTiming.Update);
    }

    static bool TryGetPersistentScene(out Scene scene)
    {
        int count = SceneManager.sceneCount;
        for (int i = 0; i < count; i++)
        {
            Scene loaded = SceneManager.GetSceneAt(i);
            if (loaded.isLoaded && IsPersistentScene(loaded))
            {
                scene = loaded;
                return true;
            }
        }

        scene = default;
        return false;
    }

    static void KeepInteractionManager(Scene previous, Scene next)
    {
        XRInteractionManager[] managers = Object.FindObjectsByType<XRInteractionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < managers.Length; i++)
        {
            XRInteractionManager manager = managers[i];
            if (manager == null)
            {
                continue;
            }

            Scene managerScene = manager.gameObject.scene;
            if (managerScene == next || managerScene.name == "DontDestroyOnLoad" || IsPersistentScene(managerScene))
            {
                continue;
            }

            if (previous.IsValid() && managerScene != previous)
            {
                continue;
            }

            if (manager.transform.parent != null)
            {
                manager.transform.SetParent(null);
            }

            SceneManager.MoveGameObjectToScene(manager.gameObject, next);
        }
    }

    static async UniTask ShowControllers(Scene scene)
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            return;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            XRInputModalityManager[] modalities = roots[i].GetComponentsInChildren<XRInputModalityManager>(true);
            for (int j = 0; j < modalities.Length; j++)
            {
                XRInputModalityManager modality = modalities[j];
                if (modality == null)
                {
                    continue;
                }

                modality.enabled = false;
                modality.enabled = true;
                RestoreCameraHeight(modality.transform);
                if (modality.leftController != null)
                {
                    modality.leftController.SetActive(true);
                }

                if (modality.rightController != null)
                {
                    modality.rightController.SetActive(true);
                }
            }
        }
    }

    static void RestoreCameraHeight(Transform modalityTransform)
    {
        XROrigin origin = modalityTransform.GetComponentInParent<XROrigin>();
        if (origin == null || origin.CameraFloorOffsetObject == null)
        {
            return;
        }

        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
        float height = origin.CameraYOffset;
        if (height < 0.01f)
        {
            height = 1.36144f;
        }

        Transform offset = origin.CameraFloorOffsetObject.transform;
        Vector3 local = offset.localPosition;
        local.y = height;
        offset.localPosition = local;
    }

    static bool IsPersistentScene(Scene scene)
    {
        return XRSession.IsSessionScene(scene)
            || AudioSceneLoader.IsAudioScene(scene)
            || EffectSceneLoader.IsEffectScene(scene);
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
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

    static bool IsPersistentScene(Scene scene)
    {
        return XRSession.IsSessionScene(scene)
            || AudioSceneLoader.IsAudioScene(scene)
            || EffectSceneLoader.IsEffectScene(scene);
    }
}
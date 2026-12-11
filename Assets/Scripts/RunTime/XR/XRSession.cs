using System;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public static class XRSession
{
    public const string OriginSceneName = "XROriginScene";
    public const string SimulatorSceneName = "XRSimulatorScene";

    static readonly List<Action> _ready = new();
    static bool _simulatorLoading;
    static Scene _gameplayScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        _gameplayScene = SceneManager.GetActiveScene();
        EnsureLoaded();
    }

    public static bool IsSessionScene(Scene scene)
    {
        return scene.name == OriginSceneName || scene.name == SimulatorSceneName;
    }

    public static void WhenReady(Action ready)
    {
        EnsureLoaded();
        if (IsSessionReady())
        {
            RemoveOutsiders();
            EnsureFallRescue();
            ready?.Invoke();
            return;
        }

        if (ready != null)
        {
            _ready.Add(ready);
        }
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsSessionScene(scene))
        {
            ActivateSceneOrigin();
            return;
        }

        _gameplayScene = scene;
        EnsureLoaded();
    }

    static void EnsureLoaded()
    {
        ActivateSceneOrigin();
        EnsureFallRescue();

        if (ShouldLoadSimulator())
        {
            if (!IsLoaded(SimulatorSceneName))
            {
                Request(SimulatorSceneName, ref _simulatorLoading);
            }

            return;
        }

        TryFinish();
    }

    public static XROrigin CurrentOrigin()
    {
        XROrigin origin = FindOrigin(_gameplayScene);
        if (origin != null)
        {
            return origin;
        }

        var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < origins.Length; i++)
        {
            if (origins[i] == null || !IsGameplayOrigin(origins[i]))
            {
                continue;
            }

            return origins[i];
        }

        return null;
    }

    static void ActivateSceneOrigin()
    {
        var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < origins.Length; i++)
        {
            XROrigin origin = origins[i];
            if (origin == null)
            {
                continue;
            }

            bool keep = IsGameplayOrigin(origin) && origin.gameObject.scene == _gameplayScene;
            if (origin.gameObject.activeSelf != keep)
            {
                origin.gameObject.SetActive(keep);
            }
        }
    }

    static bool IsGameplayOrigin(XROrigin origin)
    {
        string sceneName = origin.gameObject.scene.name;
        return sceneName != OriginSceneName
            && sceneName != SimulatorSceneName
            && sceneName != "DontDestroyOnLoad";
    }

    static XROrigin FindOrigin(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded)
        {
            return null;
        }

        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            var origin = roots[i].GetComponentInChildren<XROrigin>(true);
            if (origin != null)
            {
                return origin;
            }
        }

        return null;
    }

    static void Request(string sceneName, ref bool loading)
    {
        var scene = SceneManager.GetSceneByName(sceneName);
        if (scene.IsValid() && scene.isLoaded)
        {
            return;
        }

        if (loading)
        {
            return;
        }

        loading = true;
        var operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        if (operation == null)
        {
            loading = false;
            Debug.LogWarning($"[XRSession] {sceneName} をAdditiveで読めません。ビルド設定に入っているか確認してください。");
            return;
        }

        operation.completed += _ =>
        {
            _simulatorLoading = false;
            EnsureLoaded();
            TryFinish();
        };
    }

    static void TryFinish()
    {
        if (!IsSessionReady())
        {
            return;
        }

        ActivateSceneOrigin();
        EnsureFallRescue();
        if (_ready.Count == 0)
        {
            return;
        }

        var ready = _ready.ToArray();
        _ready.Clear();
        for (int i = 0; i < ready.Length; i++)
        {
            ready[i]?.Invoke();
        }
    }

    static bool ShouldLoadSimulator()
    {
#if !UNITY_EDITOR
        return false;
#else
        return XROriginSetup.instance != null && XROriginSetup.instance.LoadSimulator;
#endif
    }

    static bool IsSessionReady()
    {
        if (CurrentOrigin() == null)
        {
            return false;
        }

        if (!ShouldLoadSimulator())
        {
            return true;
        }

        return IsLoaded(SimulatorSceneName);
    }

    static bool IsLoaded(string sceneName)
    {
        var scene = SceneManager.GetSceneByName(sceneName);
        return scene.IsValid() && scene.isLoaded;
    }

    static void RemoveOutsiders()
    {
        ActivateSceneOrigin();

        var simulators = UnityEngine.Object.FindObjectsByType<XRInteractionSimulator>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        XRInteractionSimulator keeper = null;
        if (ShouldLoadSimulator())
        {
            for (int i = 0; i < simulators.Length; i++)
            {
                if (simulators[i] != null && simulators[i].gameObject.scene.name == SimulatorSceneName)
                {
                    keeper = simulators[i];
                    break;
                }
            }

            if (keeper == null && simulators.Length > 0)
            {
                keeper = simulators[0];
                var simulatorScene = SceneManager.GetSceneByName(SimulatorSceneName);
                if (keeper != null && simulatorScene.IsValid() && simulatorScene.isLoaded)
                {
                    keeper.transform.SetParent(null);
                    SceneManager.MoveGameObjectToScene(keeper.gameObject, simulatorScene);
                }
            }
        }

        for (int i = 0; i < simulators.Length; i++)
        {
            if (simulators[i] == null || simulators[i] == keeper)
            {
                continue;
            }

            simulators[i].gameObject.SetActive(false);
            UnityEngine.Object.DestroyImmediate(simulators[i].gameObject);
        }

        if (keeper != null)
        {
            keeper.gameObject.SetActive(true);
        }
    }

    static void EnsureFallRescue()
    {
        XROrigin origin = CurrentOrigin();
        if (origin == null)
        {
            return;
        }

        if (origin.TryGetComponent<FallRescue>(out _))
        {
            return;
        }

        origin.gameObject.AddComponent<FallRescue>();
    }
}

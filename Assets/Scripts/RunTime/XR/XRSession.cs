using System;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public static class XRSession
{
    public const string OriginSceneName = "XROriginScene";
    public const string SimulatorSceneName = "XRSimulatorScene";

    static readonly List<Action> _ready = new();
    static readonly List<InputDevice> _headDevices = new();
    static bool _originLoading;
    static bool _simulatorLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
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
            return;
        }

        EnsureLoaded();
    }

    static void EnsureLoaded()
    {
        DestroyOutsiderOrigins();

        if (!IsLoaded(OriginSceneName))
        {
            Request(OriginSceneName, ref _originLoading);
            return;
        }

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

    static void DestroyOutsiderOrigins()
    {
        var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < origins.Length; i++)
        {
            if (origins[i] == null || origins[i].gameObject.scene.name == OriginSceneName)
            {
                continue;
            }

            var originObject = origins[i].gameObject;
            originObject.SetActive(false);
            UnityEngine.Object.DestroyImmediate(originObject);
        }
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
            if (sceneName == OriginSceneName)
            {
                _originLoading = false;
            }
            else
            {
                _simulatorLoading = false;
            }

            if (!IsLoaded(sceneName))
            {
                EnsureLoaded();
                return;
            }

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

        RemoveOutsiders();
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
        return !IsRealDeviceConnected();
    }

    static bool IsRealDeviceConnected()
    {
        if (XRSettings.isDeviceActive)
        {
            return true;
        }

        _headDevices.Clear();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeadMounted, _headDevices);
        for (int i = 0; i < _headDevices.Count; i++)
        {
            if (_headDevices[i].isValid)
            {
                return true;
            }
        }

        return false;
    }

    static bool IsSessionReady()
    {
        if (!IsLoaded(OriginSceneName))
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
        var origins = UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < origins.Length; i++)
        {
            RemoveIfOutside(origins[i], OriginSceneName);
        }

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
        if (XROriginProvider.instance == null)
        {
            return;
        }

        XROrigin origin = XROriginProvider.instance.Origin;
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

    static void RemoveIfOutside(Component component, string sceneName)
    {
        if (component == null || component.gameObject.scene.name == sceneName)
        {
            return;
        }

        component.gameObject.SetActive(false);
        UnityEngine.Object.DestroyImmediate(component.gameObject);
    }
}

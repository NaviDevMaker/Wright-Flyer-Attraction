using System;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using WrightFliyer.OutoGame;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[Serializable]
public class XROriginScenePosition
{
    [field: SerializeField]
    public SceneNames SceneNames { get; private set; }

    [field: SerializeField]
    public Vector3 StartPos { get; private set; }

    [field: SerializeField]
    public bool IsSetuped { get; private set; }

    public void SetScene(SceneNames sceneNames)
    {
        SceneNames = sceneNames;
    }

    public void SetStartPos(Vector3 startPos)
    {
        StartPos = startPos;
    }

    public void MarkSetuped()
    {
        IsSetuped = true;
    }
}

public class XROriginSetup : SingletonMonoBehaviour<XROriginSetup>
{
    [SerializeField]
    List<XROriginScenePosition> _scenePositions = new();

    [SerializeField] bool _loadSimulator = true;

    public bool LoadSimulator => _loadSimulator;

#if UNITY_EDITOR
    const string SceneDirectory = "Assets/Scenes/WrightFlyerScene";
    static bool _isApplyingOriginPositions;

    void OnValidate()
    {
        if (Application.isPlaying || _isApplyingOriginPositions)
        {
            return;
        }

        EnsureSceneEntries();
        if (!HasPendingSetup())
        {
            return;
        }

        EditorApplication.delayCall -= ApplyPendingOriginPositions;
        EditorApplication.delayCall += ApplyPendingOriginPositions;
    }

    void EnsureSceneEntries()
    {
        if (_scenePositions == null)
        {
            _scenePositions = new List<XROriginScenePosition>();
        }

        int count = Enum.GetValues(typeof(SceneNames)).Length;
        for (int i = 0; i < count; i++)
        {
            var sceneName = (SceneNames)i;
            if (HasScene(sceneName))
            {
                continue;
            }

            var position = new XROriginScenePosition();
            position.SetScene(sceneName);
            _scenePositions.Add(position);
        }
    }

    bool HasPendingSetup()
    {
        for (int i = 0; i < _scenePositions.Count; i++)
        {
            if (NeedsOriginPosition(_scenePositions[i]))
            {
                return true;
            }
        }

        return false;
    }

    static bool NeedsOriginPosition(XROriginScenePosition data)
    {
        return data != null && !data.IsSetuped && data.StartPos == Vector3.zero;
    }

    void ApplyPendingOriginPositions()
    {
        if (this == null || Application.isPlaying || _isApplyingOriginPositions)
        {
            return;
        }

        _isApplyingOriginPositions = true;
        try
        {
            EnsureSceneEntries();
            bool changed = false;
            for (int i = 0; i < _scenePositions.Count; i++)
            {
                var data = _scenePositions[i];
                if (!NeedsOriginPosition(data))
                {
                    continue;
                }

                if (!TryGetXROriginPosition(data.SceneNames, out Vector3 position))
                {
                    continue;
                }

                data.SetStartPos(position);
                data.MarkSetuped();
                changed = true;
            }

            if (changed)
            {
                EditorUtility.SetDirty(this);
            }
        }
        finally
        {
            _isApplyingOriginPositions = false;
        }
    }

    static bool TryGetXROriginPosition(SceneNames sceneName, out Vector3 position)
    {
        position = default;
        string path = $"{SceneDirectory}/{sceneName}.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
        {
            return false;
        }

        var scene = EditorSceneManager.GetSceneByPath(path);
        bool opened = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            opened = true;
        }

        bool found = false;
        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            var origin = roots[i].GetComponentInChildren<XROrigin>(true);
            if (origin == null)
            {
                continue;
            }

            position = origin.transform.position;
            found = true;
            break;
        }

        if (opened)
        {
            EditorSceneManager.CloseScene(scene, true);
        }

        return found;
    }

    bool HasScene(SceneNames sceneName)
    {
        for (int i = 0; i < _scenePositions.Count; i++)
        {
            var data = _scenePositions[i];
            if (data != null && data.SceneNames == sceneName)
            {
                return true;
            }
        }

        return false;
    }
#endif

    public bool Place(string sceneName)
    {
        if (!TryGetStartPos(sceneName, out var startPos))
        {
            Debug.LogWarning($"[XROriginSetup] {sceneName} の開始位置がリストにありません。");
            return false;
        }

        XROrigin origin = XROriginProvider.instance != null ? XROriginProvider.instance.Origin : null;
        if (origin == null || origin.Camera == null)
        {
            Debug.LogWarning("[XROriginSetup] カメラが見つかりません。", this);
            return false;
        }

        Transform camera = origin.Camera.transform;
        float headHeight = camera.position.y - origin.transform.position.y;
        Vector3 cameraPosition = startPos;
        cameraPosition.y += headHeight;
        Vector3 delta = cameraPosition - camera.position;
        Transform offset = origin.CameraFloorOffsetObject != null
            ? origin.CameraFloorOffsetObject.transform
            : camera;
        offset.position += delta;
        return true;
    }

    bool TryGetStartPos(string sceneName, out Vector3 startPos)
    {
        startPos = default;
        if (_scenePositions == null)
        {
            return false;
        }

        for (int i = 0; i < _scenePositions.Count; i++)
        {
            var data = _scenePositions[i];
            if (data == null || data.SceneNames.ToString() != sceneName)
            {
                continue;
            }

            startPos = data.StartPos;
            return true;
        }

        return false;
    }
}

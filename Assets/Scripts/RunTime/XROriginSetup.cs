using System;
using System.Collections.Generic;
using UnityEngine;
using WrightFliyer.OutoGame;

[Serializable]
public class XROriginScenePosition
{
    [field: SerializeField]
    public SceneNames SceneNames { get; private set; }

    [field: SerializeField]
    public Vector3 StartPos { get; private set; }
}

public class XROriginSetup : SingletonMonoBehaviour<XROriginSetup>
{
    [SerializeField]
    List<XROriginScenePosition> _scenePositions = new();

    public void Place(string sceneName)
    {
        if (!TryGetStartPos(sceneName, out var startPos))
        {
            Debug.LogWarning($"[XROriginSetup] {sceneName} の開始位置がリストにありません。");
            return;
        }

        transform.position = startPos;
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

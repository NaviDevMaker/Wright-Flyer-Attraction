using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShakeDecter
{
    [SerializeField, Min(0f)] float _shakeSpeed = 1.2f;

    Transform[] _controllers = Array.Empty<Transform>();
    Quaternion[] _previousRotations = Array.Empty<Quaternion>();

    public void Bind(Transform xrOrigin)
    {
        _controllers = FindControllers(xrOrigin);
        _previousRotations = new Quaternion[_controllers.Length];
        Capture();
    }

    public void Capture()
    {
        for (int i = 0; i < _controllers.Length; i++)
        {
            if (_controllers[i] == null)
            {
                continue;
            }

            _previousRotations[i] = _controllers[i].rotation;
        }
    }

    public bool IsOverShakeSpeed()
    {
        bool shaking = false;
        float deltaTime = Time.deltaTime;
        for (int i = 0; i < _controllers.Length; i++)
        {
            Transform controller = _controllers[i];
            if (controller == null)
            {
                continue;
            }

            Quaternion rotation = controller.rotation;
            if (deltaTime > 0f)
            {
                float angularSpeed = Quaternion.Angle(rotation, _previousRotations[i]) / deltaTime;
                if (angularSpeed > _shakeSpeed)
                {
                    shaking = true;
                }
            }

            _previousRotations[i] = rotation;
        }

        return shaking;
    }

    static Transform[] FindControllers(Transform xrOrigin)
    {
        if (xrOrigin == null)
        {
            Debug.LogWarning("[ShakeDecter] XR Originが見つかりません。");
            return Array.Empty<Transform>();
        }

        var found = new List<Transform>();
        Transform[] children = xrOrigin.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            string name = children[i].name;
            if (name == "Left Controller" || name == "Right Controller")
            {
                found.Add(children[i]);
            }
        }

        if (found.Count == 0)
        {
            Debug.LogWarning("[ShakeDecter] コントローラーが見つかりません。");
        }

        return found.ToArray();
    }
}

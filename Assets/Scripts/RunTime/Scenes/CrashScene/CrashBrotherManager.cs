using System;
using UnityEngine;

public class CrashBrotherManager : MonoBehaviour
{
    [SerializeField] CrashBrotherController _crashBrotherController;

    public void Initialize(Func<float> currentGriderPos)
    {
        if (_crashBrotherController == null)
        {
            Debug.LogWarning("[CrashBrotherManager] CrashBrotherControllerがアサインされていません。");
            return;
        }

        _crashBrotherController.Initialize(currentGriderPos);
    }

    public void StartMove()
    {
        if (_crashBrotherController == null)
        {
            Debug.LogWarning("[CrashBrotherManager] CrashBrotherControllerがアサインされていません。");
            return;
        }

        _crashBrotherController.StartMove();
    }
}

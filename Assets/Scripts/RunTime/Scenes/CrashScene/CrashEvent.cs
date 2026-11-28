using Cysharp.Threading.Tasks;
using UnityEngine;

public class CrashEvent : EventBase
{
    [SerializeField] CrashEventManager _crashEventManager;

    protected override void StartEvent()
    {
        if (_isStartedEvent)
        {
            return;
        }

        base.StartEvent();
        if (ActionManager.instance != null)
        {
            ActionManager.instance.LockMovement();
        }
        else
        {
            Debug.LogWarning("[CrashEvent] ActionManagerが見つかりません。");
        }

        if (_crashEventManager == null)
        {
            Debug.LogWarning("[CrashEvent] CrashEventManagerが見つかりません。");
            return;
        }

        _crashEventManager.StartClashEvent().Forget();
    }
}

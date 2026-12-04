using Cysharp.Threading.Tasks;
using UnityEngine;

public class LastFlightSceneEvent : EventBase
{
    [SerializeField] LastFlightEventManager _lastFlightEventManager;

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
            Debug.LogWarning("[LastFlightSceneEvent] ActionManagerが見つかりません。", this);
        }

        if (_lastFlightEventManager == null)
        {
            Debug.LogWarning("[LastFlightSceneEvent] LastFlightEventManagerがアサインされていません。", this);
            return;
        }

        _lastFlightEventManager.StartLastFlightEvent().Forget();
    }
}

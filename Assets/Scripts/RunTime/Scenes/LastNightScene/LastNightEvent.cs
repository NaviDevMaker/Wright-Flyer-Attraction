using Cysharp.Threading.Tasks;
using UnityEngine;

public class LastNightEvent : EventBase
{
    [SerializeField] LastNightEventManager _lastNightEventManager;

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
            Debug.LogWarning("[LastNightEvent] ActionManagerが見つかりません。", this);
        }

        if (_lastNightEventManager == null)
        {
            Debug.LogWarning("[LastNightEvent] LastNightEventManagerがアサインされていません。", this);
            return;
        }

        _lastNightEventManager.StartLastSceneEvent().Forget();
    }
}

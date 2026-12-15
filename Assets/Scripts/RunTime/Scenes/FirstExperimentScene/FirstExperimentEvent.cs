using UnityEngine;

public class FirstExperimentEvent : EventBase
{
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
    }
}

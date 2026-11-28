using UnityEngine;

public class SecondExperimentEvent : EventBase
{
    [SerializeField] SecondExperimentManager _secondExperimentManager;

    public override void Initialize(EventTriggerBase trigger)
    {
        base.Initialize(trigger);
        if (_secondExperimentManager == null)
        {
            Debug.LogWarning("[SecondExperimentEvent] SecondExperimentManagerがアサインされていません。", this);
            return;
        }

        _secondExperimentManager.Initialize();
    }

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
            Debug.LogWarning("[SecondExperimentEvent] ActionManagerが見つかりません。", this);
        }
    }
}

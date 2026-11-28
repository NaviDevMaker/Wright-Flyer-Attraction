using UnityEngine;

public class FirstFlySceneEvent : EventBase
{
    [SerializeField] private FirstFlyBrother _firstFlyBrother;

    protected override void StartEvent()
    {
        if (_isStartedEvent)
        {
            Debug.Log("eventはすでに発火されています");
            return;
        }
        base.StartEvent();
        if (ActionManager.instance != null)
        {
            ActionManager.instance.LockMovement();
        }
        else
        {
            Debug.LogWarning("[FirstFlySceneEvent] ActionManagerが見つかりません。");
        }

        if (_firstFlyBrother != null)
        {
            _firstFlyBrother.ChangeState(_firstFlyBrother.Step1State);
        }
        else
        {
            Debug.LogWarning("[FirstFlySceneEvent] FirstFlyBrotherがアサインされていません。");
        }
    }
}

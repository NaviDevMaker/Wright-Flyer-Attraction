using UnityEngine;
using Game.Environment;
public class StartSceneEvent : EventBase
{
    [SerializeField]   private StartSceneBrotherManager _startSceneBrotherManager;
    [SerializeField] GroundMoveManager _groundMoveManager;

    public override void Initialize(EventTriggerBase trigger)
    {
        base.Initialize(trigger);
        if (_groundMoveManager == null || _startSceneBrotherManager == null)
        {
            Debug.LogWarning("[StartSceneEvent] GroundMoveManagerかStartSceneBrotherManagerがありません。", this);
            return;
        }

        _groundMoveManager.Initialize(_startSceneBrotherManager.IsConversationState);
    }
    protected override void StartEvent()
    {
        if (_isStartedEvent)
        {
            Debug.Log("�C�x���g�͂��łɔ��΍ς݂ł�");
            return;
        }
        base.StartEvent();
        if (ActionManager.instance != null)
        {
            ActionManager.instance.LockMovement();
        }
        else
        {
            Debug.LogWarning("[StartSceneEvent] ActionManagerが見つかりません。");
        }
        if (_startSceneBrotherManager != null)
        {
            // StartSceneBrotherManagerに対してStartBroterMove()を呼び出す
            // （StartBroterMove() がpublicである必要があります。必要に応じてStartSceneBrotherManagerも修正してください）
            _startSceneBrotherManager.StartBroterMove();
        }
        else
        {
            Debug.LogWarning("[StartSceneEvent] StartSceneBrotherManagerがアサインされていません。");
        }
    }
}

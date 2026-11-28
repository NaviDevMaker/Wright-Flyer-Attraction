using UnityEngine;

public class IdleState : StateBase<CrashBrotherController>
{
    public IdleState(CrashBrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
    }

    public override void OnExit()
    {
    }

    public override void OnUpdate()
    {
        if (_owner.CurrentGriderPos == null)
        {
            return;
        }

        float currentGriderPos = _owner.CurrentGriderPos();
        if (_owner.EscapeNormalizedPos <= currentGriderPos)
        {
            _owner.ChangeState(_owner.EscapeState);
        }
    }
}

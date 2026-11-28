using UnityEngine;

public class SolveState : StateBase<SucessSceneBrotherController>
{
    public SolveState(SucessSceneBrotherController owner) : base(owner)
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
        if (_owner.Player == null)
        {
            return;
        }

        _owner.LookAtHorizontal(_owner.Player.position);
    }
}

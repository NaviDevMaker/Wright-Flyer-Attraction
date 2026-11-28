using UnityEngine;

public class ThinkState : StateBase<SucessSceneBrotherController>
{
    public ThinkState(SucessSceneBrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        if (_owner.Animator == null)
        {
            Debug.LogWarning("[ThinkState] Animatorが見つかりません。");
            return;
        }

        _owner.Animator.Play("Think");
    }

    public override void OnExit()
    {
    }

    public override void OnUpdate()
    {
        if (_owner.PlanePosition == null)
        {
            return;
        }

        _owner.LookAtHorizontal(_owner.PlanePosition());
    }
}

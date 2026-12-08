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

        ControllerMotion.PlayWithSe(_owner.Animator, _owner.transform, "Think", SEType.Think, _owner.destroyCancellationToken);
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

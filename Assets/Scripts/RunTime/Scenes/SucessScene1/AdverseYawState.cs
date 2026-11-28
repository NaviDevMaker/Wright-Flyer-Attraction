using UnityEngine;

public class AdverseYawState : StateBase<AutoFlightPlane>
{
    float _elapsed;

    public AdverseYawState(AutoFlightPlane owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        _elapsed = 0f;
    }

    public override void OnExit()
    {
    }

    public override void OnUpdate()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / _owner.AdverseYawDuration));
        float roll = -_owner.TurnSign * _owner.RollAngle * progress;
        float yawOffset = -_owner.TurnSign * _owner.AdverseYawAngle * progress;
        _owner.ApplyFlightPose(_owner.ManeuverStartHeading + yawOffset, roll);

        if (_elapsed < _owner.AdverseYawDuration)
        {
            return;
        }

        _owner.ChangeState(_owner.TurningState);
    }
}

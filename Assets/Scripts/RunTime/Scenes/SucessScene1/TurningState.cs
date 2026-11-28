using UnityEngine;

public class TurningState : StateBase<AutoFlightPlane>
{
    float _elapsed;

    public TurningState(AutoFlightPlane owner) : base(owner)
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
        float turnProgress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / _owner.TurnDuration));
        float recoverProgress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / _owner.YawRecoverDuration));
        float heading = _owner.ManeuverStartHeading + _owner.ManeuverTurnAngle * _owner.TurnSign * turnProgress;
        float yawOffset = Mathf.Lerp(-_owner.TurnSign * _owner.AdverseYawAngle, 0f, recoverProgress);
        float rollProgress = 1f - Mathf.SmoothStep(0.7f, 1f, turnProgress);
        float roll = -_owner.TurnSign * _owner.RollAngle * rollProgress;

        _owner.Heading = heading;
        _owner.ApplyFlightPose(heading + yawOffset, roll);

        float maneuverDuration = Mathf.Max(_owner.TurnDuration, _owner.YawRecoverDuration);
        if (_elapsed < maneuverDuration)
        {
            return;
        }

        _owner.Heading = _owner.ManeuverStartHeading + _owner.ManeuverTurnAngle * _owner.TurnSign;
        _owner.SetRandomTarget();
        _owner.ChangeState(_owner.FlyingState);
    }
}

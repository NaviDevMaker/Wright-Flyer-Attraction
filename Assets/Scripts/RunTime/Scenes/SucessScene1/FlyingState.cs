using UnityEngine;

public class FlyingState : StateBase<AutoFlightPlane>
{
    public FlyingState(AutoFlightPlane owner) : base(owner)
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
        if (_owner.ShouldTurnBack())
        {
            _owner.BeginTurn();
            return;
        }

        Vector3 toTarget = _owner.TargetPoint - _owner.transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude <= _owner.ArriveDistance * _owner.ArriveDistance)
        {
            _owner.BeginRandomTurn();
            return;
        }

        if (toTarget.sqrMagnitude > 0.001f)
        {
            float desiredYaw = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
            _owner.Heading = Mathf.MoveTowardsAngle(_owner.Heading, desiredYaw, _owner.FlyYawSpeed * Time.deltaTime);
        }

        _owner.ApplyFlightPose(_owner.Heading, 0f);
    }
}

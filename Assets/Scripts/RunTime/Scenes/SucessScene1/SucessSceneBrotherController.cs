using System;
using Unity.XR.CoreUtils;
using UnityEngine;

public class SucessSceneBrotherController : ContolleBase<SucessSceneBrotherController>
{
    ThinkState _thinkState;
    SolveState _solveState;
    Transform _player;

    public Func<Vector3> PlanePosition { get; private set; }
    public Transform Player => _player;
    public ThinkState ThinkState => _thinkState;
    public SolveState SolveState => _solveState;

    protected override void Awake()
    {
        base.Awake();
        XROrigin origin = XROriginProvider.instance.Origin;
        if (origin == null)
        {
            Debug.LogWarning("[SucessSceneBrotherController] Playerが見つかりません。", this);
        }
        else
        {
            _player = origin.transform;
        }

        _thinkState = new ThinkState(this);
        _solveState = new SolveState(this);
    }

    public void Initialize(Func<Vector3> planePosition)
    {
        PlanePosition = planePosition;
    }

    public void StartThink()
    {
        ChangeState(_thinkState);
    }

    public void StartSolve()
    {
        ChangeState(_solveState);
    }

    public void LookAtHorizontal(Vector3 worldPosition)
    {
        Vector3 direction = worldPosition - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
    }
}

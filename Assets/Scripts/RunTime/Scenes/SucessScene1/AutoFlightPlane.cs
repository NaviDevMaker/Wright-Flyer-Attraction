using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class AutoFlightPlane : MonoBehaviour
{
    [Header("飛行範囲")]
    [SerializeField] Vector3 _center = Vector3.zero;
    [SerializeField] float _width = 40f;
    [SerializeField] float _depth = 40f;
    [SerializeField] float _height = 10f;
    [Tooltip("目標地点を境界から内側へ離す距離")]
    [SerializeField] float _targetEdgeMargin = 6f;
    [Tooltip("この距離まで境界へ近づいたら旋回を始める")]
    [SerializeField] float _boundaryDistance = 5f;

    [Header("通常飛行")]
    [SerializeField] float _speed = 8f;
    [SerializeField] float _flyYawSpeed = 35f;
    [SerializeField] float _arriveDistance = 4f;

    [Header("旋回")]
    [SerializeField] float _turnAngle = 90f;
    [SerializeField] float _turnDuration = 2.5f;

    [Header("アドバース・ヨー")]
    [SerializeField] float _rollAngle = 25f;
    [SerializeField] float _adverseYawAngle = 12f;
    [SerializeField] float _adverseYawDuration = 0.35f;
    [SerializeField] float _yawRecoverDuration = 0.6f;
    [SerializeField] int _turnCount;

    readonly FlightArea _area = new();
    FlyingState _flyingState;
    AdverseYawState _adverseYawState;
    TurningState _turningState;
    StateBase<AutoFlightPlane> _currentState;
    bool _startedGriderSe;

    public FlightArea Area => _area;
    public Vector3 TargetPoint { get; private set; }
    public float Heading { get; set; }
    public float ManeuverStartHeading { get; private set; }
    public float ManeuverTurnAngle { get; private set; }
    public int TurnSign { get; private set; }
    public float Speed => _speed;
    public float FlyYawSpeed => _flyYawSpeed;
    public float ArriveDistance => _arriveDistance;
    public float TurnAngle => _turnAngle;
    public float TurnDuration => Mathf.Max(_turnDuration, 0.01f);
    public float RollAngle => _rollAngle;
    public float AdverseYawAngle => _adverseYawAngle;
    public float AdverseYawDuration => Mathf.Max(_adverseYawDuration, 0.01f);
    public float YawRecoverDuration => Mathf.Max(_yawRecoverDuration, 0.01f);
    public int TurnCount => _turnCount;
    public FlyingState FlyingState => _flyingState;
    public AdverseYawState AdverseYawState => _adverseYawState;
    public TurningState TurningState => _turningState;

    public void Initialize()
    {
        RefreshArea();
        Heading = transform.eulerAngles.y;
        _flyingState = new FlyingState(this);
        _adverseYawState = new AdverseYawState(this);
        _turningState = new TurningState(this);
        _currentState = null;
        _turnCount = 0;
    }

    public void StartFly()
    {
        if (_flyingState == null)
        {
            Initialize();
        }

        Vector3 position = transform.position;
        position.y = _area.Height;
        transform.position = position;
        SetRandomTarget();
        ChangeState(_flyingState);
        if (!_startedGriderSe)
        {
            _startedGriderSe = true;
            PlayGriderSeAsync(transform, destroyCancellationToken).Forget();
        }
    }

    async UniTaskVoid PlayGriderSeAsync(Transform target, CancellationToken token)
    {
        int griderIndex = 0;
        try
        {
            while (!token.IsCancellationRequested && target != null && AudioManager.instance == null)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            if (token.IsCancellationRequested || target == null || AudioManager.instance == null)
            {
                return;
            }

            AudioManager.instance.PlaySE(SEType.Grider, target.position, out griderIndex);
            while (!token.IsCancellationRequested && target != null)
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.SetSEPosition(griderIndex, SEType.Grider, target.position);
                }

                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopSE(griderIndex, SEType.Grider);
            }
        }
    }

    void Update()
    {
        RefreshArea();
        _currentState?.OnUpdate();
    }

    public void ChangeState(StateBase<AutoFlightPlane> nextState)
    {
        _currentState?.OnExit();
        _currentState = nextState;
        _currentState.OnEnter();
    }

    public void SetRandomTarget()
    {
        TargetPoint = _area.GetRandomTarget();
    }

    public bool ShouldTurnBack()
    {
        Vector3 position = transform.position;
        bool nearBoundary = _area.IsNearBoundary(position);
        bool outside = _area.IsOutside(position);
        if (!nearBoundary && !outside)
        {
            return false;
        }

        Vector3 fromCenter = position - _area.Center;
        fromCenter.y = 0f;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (fromCenter.sqrMagnitude < 0.001f || forward.sqrMagnitude < 0.001f)
        {
            return false;
        }

        bool headingOutward = Vector3.Dot(forward.normalized, fromCenter.normalized) > 0.15f;
        return headingOutward;
    }

    public void BeginTurn()
    {
        if (_currentState != _flyingState)
        {
            return;
        }

        Vector3 toCenter = _area.Center - transform.position;
        toCenter.y = 0f;
        float desiredYaw = Mathf.Atan2(toCenter.x, toCenter.z) * Mathf.Rad2Deg;
        float delta = Mathf.DeltaAngle(Heading, desiredYaw);
        if (Mathf.Abs(delta) < 1f)
        {
            delta = _turnAngle;
        }

        TurnSign = delta >= 0f ? 1 : -1;
        ManeuverTurnAngle = Mathf.Abs(delta);
        ManeuverStartHeading = Heading;
        _turnCount++;
        ChangeState(_adverseYawState);
    }

    public void BeginRandomTurn()
    {
        if (_currentState != _flyingState)
        {
            return;
        }

        TurnSign = Random.value < 0.5f ? 1 : -1;
        ManeuverTurnAngle = _turnAngle;
        ManeuverStartHeading = Heading;
        _turnCount++;
        ChangeState(_adverseYawState);
    }

    public void ApplyFlightPose(float headingYaw, float rollDegrees)
    {
        Quaternion heading = Quaternion.AngleAxis(headingYaw, Vector3.up);
        Quaternion bank = Quaternion.AngleAxis(rollDegrees, Vector3.forward);
        transform.rotation = heading * bank;

        Vector3 position = transform.position + transform.forward * _speed * Time.deltaTime;
        transform.position = _area.ClampPosition(position);
    }

    void RefreshArea()
    {
        float travelDistance = _speed * (AdverseYawDuration + TurnDuration);
        float maxMargin = Mathf.Min(_width, _depth) * 0.35f;
        float margin = Mathf.Clamp(Mathf.Max(_boundaryDistance, travelDistance * 0.45f), 0f, maxMargin);
        _area.Set(_center, _width, _depth, _height, _targetEdgeMargin, margin);
    }

    void OnDrawGizmos()
    {
        RefreshArea();
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.9f);
        Vector3 previous = _area.GetCorner(3);
        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = _area.GetCorner(i);
            Gizmos.DrawLine(previous, corner);
            previous = corner;
        }

        Gizmos.color = Color.white;
        Gizmos.DrawSphere(new Vector3(_area.Center.x, _area.Height, _area.Center.z), 0.35f);

        if (!Application.isPlaying)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(TargetPoint, 0.45f);
        Gizmos.DrawLine(transform.position, TargetPoint);
    }
}

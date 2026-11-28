using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SampleGrider : PointBase
{
    const float ArriveDistance = 0.01f;

    [SerializeField] GameObject _targetObj;
    [SerializeField] GameObject _verticalStabilizer;
    [SerializeField] GriderBehaviour _griderBehaviour = new();
    [SerializeField] GriderBehaviour _stabilizerBehaviour = new();
    [SerializeField] ShakeDecter _shakeDecter = new();
    [SerializeField, Min(0f)] float _raiseAmount = 1f;
    [SerializeField, Min(0f)] float _returnSpeed = 0.4f;

    Collider[] _colliders;
    Vector3 _stabilizerInitialPosition;
    bool _waitingSelect;
    UniTaskCompletionSource _selected;

    public GameObject TargetObj => _targetObj;
    public GameObject VerticalStabilizer => _verticalStabilizer;
    public GriderBehaviour GriderBehaviour => _griderBehaviour;

    protected override void Awake()
    {
        if (_targetObj == null)
        {
            _targetObj = gameObject;
        }

        base.Awake();
        _colliders = GetComponents<Collider>();
        _griderBehaviour.Hide(_targetObj, gameObject);
        PrepareStabilizer();
        var origin = XROriginProvider.instance.Origin;
        _shakeDecter.Bind(origin != null ? origin.transform : null);
        SetPointReactive(false);
    }

    public async UniTask StartBuildAction()
    {
        await _griderBehaviour.AppearAsync(_targetObj, gameObject, destroyCancellationToken);
        SetPointReactive(true);
        await WaitForPointAsync();
        SetPointReactive(false);
        await SetStablizer();
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        if (!_waitingSelect)
        {
            return;
        }

        _waitingSelect = false;
        _selected?.TrySetResult();
    }

    async UniTask WaitForPointAsync()
    {
        _selected = new UniTaskCompletionSource();
        _waitingSelect = true;
        await _selected.Task.AttachExternalCancellation(destroyCancellationToken);
    }

    void PrepareStabilizer()
    {
        if (_verticalStabilizer == null)
        {
            Debug.LogWarning("[SampleGrider] Vertical Stabilizerがアサインされていません。", this);
            return;
        }

        _stabilizerInitialPosition = _verticalStabilizer.transform.position;
        Vector3 raised = _stabilizerInitialPosition;
        raised.y += _raiseAmount;
        _verticalStabilizer.transform.position = raised;
        _stabilizerBehaviour.Hide(_verticalStabilizer, gameObject);
    }

    async UniTask SetStablizer()
    {
        if (_verticalStabilizer == null)
        {
            Debug.LogWarning("[SampleGrider] Vertical Stabilizerがアサインされていません。", this);
            return;
        }

        await _stabilizerBehaviour.AppearAsync(_verticalStabilizer, gameObject, destroyCancellationToken);
        _shakeDecter.Capture();
        Transform stabilizer = _verticalStabilizer.transform;
        while (Vector3.Distance(stabilizer.position, _stabilizerInitialPosition) > ArriveDistance)
        {
            if (_shakeDecter.IsOverShakeSpeed())
            {
                stabilizer.position = Vector3.MoveTowards(
                    stabilizer.position,
                    _stabilizerInitialPosition,
                    _returnSpeed * Time.deltaTime);
            }

            await UniTask.Yield(PlayerLoopTiming.Update, destroyCancellationToken);
        }

        stabilizer.position = _stabilizerInitialPosition;
    }

    void SetPointReactive(bool isReactive)
    {
        enabled = isReactive;
        if (_colliders == null)
        {
            return;
        }

        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null)
            {
                _colliders[i].enabled = isReactive;
            }
        }
    }
}

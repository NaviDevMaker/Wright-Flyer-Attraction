using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SampleGrider : PointBase
{
    [SerializeField] GameObject _targetObj;
    [SerializeField] GameObject _verticalStabilizer;
    [SerializeField] GriderBehaviour _griderBehaviour = new();
    [SerializeField] RaisedPart _stabilizer = new();
    [SerializeField] CreateEffect _createEffect = new();
    [SerializeField] ShakeDecter _shakeDecter = new();

    readonly PointSelection _point = new();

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
        _point.Bind(gameObject);
        _griderBehaviour.Hide(_targetObj, gameObject);
        PrepareStabilizer();
        _point.SetReactive(this, false);
    }

    public async UniTask StartBuildAction()
    {
        await _griderBehaviour.AppearAsync(_targetObj, gameObject, destroyCancellationToken);
        await WaitForPointAsync();
        await SetStablizer();
        await PlayCreateEffect();
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        _point.OnSelected();
    }

    async UniTask WaitForPointAsync()
    {
        _point.SetReactive(this, true);
        await _point.WaitAsync(destroyCancellationToken);
        _point.SetReactive(this, false);
    }

    void PrepareStabilizer()
    {
        if (_verticalStabilizer == null)
        {
            Debug.LogWarning("[SampleGrider] Vertical Stabilizerがアサインされていません。", this);
            return;
        }

        _stabilizer.HideRaised(_verticalStabilizer, gameObject);
    }

    async UniTask SetStablizer()
    {
        if (_verticalStabilizer == null)
        {
            Debug.LogWarning("[SampleGrider] Vertical Stabilizerがアサインされていません。", this);
            return;
        }

        await _stabilizer.AppearAsync(_verticalStabilizer, gameObject, destroyCancellationToken);
        BindShakeTarget();
        _shakeDecter.Capture();
        await _stabilizer.MoveToInitialYAsync(
            _verticalStabilizer.transform,
            () => _shakeDecter.IsOverShakeSpeed(),
            destroyCancellationToken);
    }

    void BindShakeTarget()
    {
        var origin = XROriginProvider.instance != null ? XROriginProvider.instance.Origin : null;
        _shakeDecter.Bind(origin != null ? origin.transform : null);
    }

    UniTask PlayCreateEffect()
    {
        Vector3 position = _targetObj != null ? _targetObj.transform.position : transform.position;
        return _createEffect.PlayAsync(position, GetInstanceID(), this);
    }
}

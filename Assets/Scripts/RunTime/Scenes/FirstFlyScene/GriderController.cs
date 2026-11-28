using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;
public class GriderController : MonoBehaviour
{
    protected CinemachineSplineCart _griderCart;
    [SerializeField] SplineContainer _splineContainer;
    [Header("‚QT–ÚˆÈ~‚ÌŠJŽnˆÊ’u")]
    [SerializeField] float _normalizedPos = 0.5f;

    [SerializeField] float _moveSpeed = 0.5f;
    const int knokIndex = 2;

    [SerializeField] float _maxRandom = 1.1f;
    [SerializeField] float _minRandom = 0.9f;

    float _maxSpeed;
    float _minSpeed;
    [SerializeField] bool _isActivatedCart = false;
    float _changeSpeedInterval = 0.5f;
    float _elapsedTime;

    SplineAutoDolly.FixedSpeed _autoDolly;
    private void Awake()
    {
        Initialize();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        RefreshCurrentNormalizedPos();
        if (!_isActivatedCart) return;
        _elapsedTime += Time.deltaTime;
        if (CanChangeSpeed() && _elapsedTime >= _changeSpeedInterval)
        {
            _elapsedTime = 0;
            SetRandomCartSpeed();
        }
        if (ShouldResetSplineAtEnd() && _griderCart.SplinePosition >= 1.0f) SetStartPosToAir();
    }

    protected virtual void RefreshCurrentNormalizedPos()
    {
    }

    protected virtual bool CanChangeSpeed()
    {
        return IsChangableSpeed();
    }

    protected virtual bool ShouldResetSplineAtEnd()
    {
        return true;
    }

    protected virtual void Initialize()
    {
        _griderCart = GetComponent<CinemachineSplineCart>();
        _autoDolly = _griderCart.AutomaticDolly.Method as SplineAutoDolly.FixedSpeed;
        if (_griderCart == null || _autoDolly == null)
        {
            Debug.LogWarning("The cart cmp doesn't attached!!");
            return;
        }
        SetupNormalizedPos();
        if(_griderCart.AutomaticDolly.Enabled) _griderCart.AutomaticDolly.Enabled = _isActivatedCart;
        _autoDolly.Speed = _moveSpeed;
        _maxSpeed = _moveSpeed * _maxRandom;
        _minSpeed = _moveSpeed * _minRandom;
    }

    protected virtual void SetupNormalizedPos()
    {
        _normalizedPos = GetNoromalizedPos();
    }

    public void ActivateCart()
    {
        _isActivatedCart = true;
        if (_griderCart == null)
        {
            Debug.LogWarning("The cart cmp doesn't attached!!");
            return;
        }

        _griderCart.AutomaticDolly.Enabled = true;
    }

    void SetStartPosToAir()
    {
        _griderCart.SplinePosition = _normalizedPos;
    }

    float GetNoromalizedPos()
    {
        if (_splineContainer == null) return default;
        var spline = _splineContainer.Spline;
        return SplineUtility.CurveToSplineT(
            spline,
            knokIndex
            );
    }
    bool IsChangableSpeed()
    {
        var currentPos = _griderCart.SplinePosition;
        return currentPos >= _normalizedPos;
    }
    void SetRandomCartSpeed()
    {
        var randomSpeed = Mathf.Max(Random.Range(_minSpeed, _maxSpeed),0f);     
        _autoDolly.Speed = randomSpeed;
    }
}

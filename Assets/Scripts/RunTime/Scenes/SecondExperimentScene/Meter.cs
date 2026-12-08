using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Meter : MonoBehaviour
{
    [SerializeField] float _startAngle = -90f;
    [SerializeField, Min(0f)] float _moveAmount = 15f;
    [SerializeField, Min(0f)] float _returnAmount = 40f;
    [SerializeField, Min(0f)] float _shakeSpeed = 1.2f;
    [SerializeField] GameObject _meterBackObj;
    [SerializeField] GameObject _fan;

    float _angle;
    float _maxAngle;
    float _baseEulerX;
    float _baseEulerY;
    bool _hasBaseEuler;
    bool _isTriggerd;
    bool _isCompleted;
    bool _isPlayingWind;
    bool _isPlayingZuudou;
    int _zuudouSeIndex;
    Func<UniTask> OnCompleteMeter;
    Transform[] _controllers = Array.Empty<Transform>();
    Quaternion[] _previousRotations = Array.Empty<Quaternion>();

    public void Initialize(Transform xrOrigin, Func<UniTask> onCompleteMeter)
    {
        OnCompleteMeter = onCompleteMeter;
        CacheBaseEuler();
        _maxAngle = -_startAngle;
        _angle = _startAngle;
        ApplyAngle();
        _controllers = FindControllers(xrOrigin);
        _previousRotations = new Quaternion[_controllers.Length];
        CaptureRotations();
    }

    public void StartMeter()
    {
        _isTriggerd = true;
        _isCompleted = false;
        _maxAngle = -_startAngle;
        _angle = _startAngle;
        ApplyAngle();
        CaptureRotations();
        SetVisible(true);
    }

    public void SetVisible(bool active)
    {
        if (_meterBackObj != null)
        {
            _meterBackObj.SetActive(active);
        }

        gameObject.SetActive(active);
    }

    void Update()
    {
        if (!_isTriggerd || _isCompleted)
        {
            return;
        }

        bool shaking = DetectShake();
        UpdateWindEffect(shaking);
        UpdateZuudouSe(shaking);
        if (shaking)
        {
            _angle = Mathf.MoveTowards(_angle, _maxAngle, _moveAmount * Time.deltaTime);
        }
        else
        {
            _angle = Mathf.MoveTowards(_angle, _startAngle, _returnAmount * Time.deltaTime);
        }

        ApplyAngle();
        if (Mathf.Abs(_angle - _maxAngle) > 0.01f)
        {
            return;
        }

        _angle = _maxAngle;
        ApplyAngle();
        _isCompleted = true;
        StopWindEffect();
        StopZuudouSe();
        OnCompleteMeter?.Invoke().Forget();
    }

    void UpdateWindEffect(bool shaking)
    {
        if (shaking)
        {
            if (_isPlayingWind)
            {
                return;
            }

            PlayWindEffect();
            return;
        }

        if (_isPlayingWind)
        {
            StopWindEffect();
        }
    }

    void PlayWindEffect()
    {
        if (_fan == null)
        {
            Debug.LogWarning("[Meter] Fanがアサインされていません。", this);
            return;
        }

        if (EffectManager.instance == null || EffectManager.instance.HuudouWindEffect == null)
        {
            return;
        }

        _isPlayingWind = true;
        var set = new PlayEffectSet
        {
            Position = _fan.transform.position + Vector3.up * 1.0f
                        + Vector3.right * 1.0f,
            Scale = new Vector3(1f, 1.5f, 1f),
            Index = GetInstanceID(),
            IsLoop = true,
            IsDesignate = true
        };
        EffectManager.instance.HuudouWindEffect.PlayEffect(set).Forget();
    }

    void StopWindEffect()
    {
        if (!_isPlayingWind)
        {
            return;
        }

        _isPlayingWind = false;
        if (EffectManager.instance == null || EffectManager.instance.HuudouWindEffect == null)
        {
            return;
        }

        EffectManager.instance.HuudouWindEffect.StopEffect(new StopEffectSet { Index = GetInstanceID() });
    }

    void UpdateZuudouSe(bool shaking)
    {
        if (shaking)
        {
            if (_isPlayingZuudou)
            {
                return;
            }

            PlayZuudouSe();
            return;
        }

        if (_isPlayingZuudou)
        {
            StopZuudouSe();
        }
    }

    void PlayZuudouSe()
    {
        if (AudioManager.instance == null)
        {
            return;
        }

        Vector3 position = _fan != null ? _fan.transform.position : transform.position;
        _isPlayingZuudou = true;
        AudioManager.instance.PlaySE(SEType.ZuudouZixtuken, position, out _zuudouSeIndex);
    }

    void StopZuudouSe()
    {
        if (!_isPlayingZuudou)
        {
            return;
        }

        _isPlayingZuudou = false;
        if (AudioManager.instance == null)
        {
            return;
        }

        AudioManager.instance.StopSE(_zuudouSeIndex, SEType.ZuudouZixtuken);
        _zuudouSeIndex = 0;
    }

    void OnDisable()
    {
        StopZuudouSe();
    }

    bool DetectShake()
    {
        bool shaking = false;
        float deltaTime = Time.deltaTime;
        for (int i = 0; i < _controllers.Length; i++)
        {
            Transform controller = _controllers[i];
            if (controller == null)
            {
                continue;
            }

            Quaternion rotation = controller.rotation;
            if (deltaTime > 0f)
            {
                float angularSpeed = Quaternion.Angle(rotation, _previousRotations[i]) / deltaTime;
                if (angularSpeed > _shakeSpeed)
                {
                    shaking = true;
                }
            }

            _previousRotations[i] = rotation;
        }

        return shaking;
    }

    void CaptureRotations()
    {
        for (int i = 0; i < _controllers.Length; i++)
        {
            if (_controllers[i] == null)
            {
                continue;
            }

            _previousRotations[i] = _controllers[i].rotation;
        }
    }

    Transform[] FindControllers(Transform xrOrigin)
    {
        if (xrOrigin == null)
        {
            Debug.LogWarning("[Meter] XR Originが見つかりません。", this);
            return Array.Empty<Transform>();
        }

        var found = new List<Transform>();
        Transform[] children = xrOrigin.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            string name = children[i].name;
            if (name == "Left Controller" || name == "Right Controller")
            {
                found.Add(children[i]);
            }
        }

        if (found.Count == 0)
        {
            Debug.LogWarning("[Meter] コントローラーが見つかりません。", this);
        }

        return found.ToArray();
    }

    void CacheBaseEuler()
    {
        if (_hasBaseEuler)
        {
            return;
        }

        Vector3 euler = transform.localEulerAngles;
        _baseEulerX = euler.x;
        _baseEulerY = euler.y;
        _hasBaseEuler = true;
    }

    void ApplyAngle()
    {
        transform.localRotation = Quaternion.Euler(_baseEulerX, _baseEulerY, _angle);
    }
}

using Cysharp.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class SecondExperimentManager : MonoBehaviour
{
    [SerializeField] CounterPresenter _counter;
    [SerializeField] ClayMeshDeformer _clayMeshDeformer;
    [SerializeField] SpecificCountShow _specificCountShow = new SpecificCountShow();
    [SerializeField] GameObject _sucessObject;
    [SerializeField] Meter _meter;
    [SerializeField] float _effectDuration = 1f;

    readonly ObjectChanger _objectChanger = new ObjectChanger();

    private void Awake()
    {
        if (_meter != null)
        {
            _meter.SetVisible(false);
        }

        if (_clayMeshDeformer == null || _sucessObject == null) return;
        _objectChanger.Switch(_sucessObject, _clayMeshDeformer.gameObject, false);
    }
    public void Initialize()
    {
        if (_counter == null)
        {
            Debug.LogWarning("[SecondExperimentManager] Counterがアサインされていません。", this);
        }
        else
        {
            _counter.Initialize(OnCountMax, OnSpecificCount);
        }

        Restart();
        SetupMeter();
    }

    void SetupMeter()
    {
        if (_meter == null)
        {
            Debug.LogWarning("[SecondExperimentManager] Meterがアサインされていません。", this);
            return;
        }

        XROrigin origin = XROriginProvider.instance.Origin;
        if (origin == null)
        {
            Debug.LogWarning("[SecondExperimentManager] XR Originが見つかりません。", this);
            _meter.Initialize(null, OnCompleteMeter);
            return;
        }

        _meter.Initialize(origin.transform, OnCompleteMeter);
    }

    UniTask OnSpecificCount(int count)
    {
        if (_specificCountShow == null)
        {
            return UniTask.CompletedTask;
        }

        return _specificCountShow.ShowSpecificLog(count);
    }

    async UniTask OnCountMax()
    {
        if (_clayMeshDeformer != null)
        {
            _clayMeshDeformer.Stop();
        }

        await PlayChangeEffects();
        SwitchToSuccess();

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[SecondExperimentManager] DialogManagerが見つかりません。", this);
            return;
        }

        await DialogManager.instance.ShowDialog(DialogStep.Step1);
        if (this == null)
        {
            return;
        }

        if (_meter != null)
        {
            SetupMeter();
            _meter.StartMeter();
        }
    }

    async UniTask PlayChangeEffects()
    {
        Vector3 position = _clayMeshDeformer != null ? _clayMeshDeformer.transform.position : transform.position;
        var effectSet = new PlayEffectSet
        {
            Position = position,
            Scale = new Vector3(3f, 3f, 3f),
            Index = GetInstanceID(),
            IsDesignate = true,
            Duration = _effectDuration
        };
        var animationSet = new PlayAnimationSet
        {
            Position = position,
            Scale = new Vector3(2f, 2f, 2f),
            Index = GetInstanceID(),
            IsDesignate = true,
            Duration = _effectDuration
        };

        UniTask smokeTask = EffectManager.instance != null && EffectManager.instance.SmokeEffect != null
            ? EffectManager.instance.SmokeEffect.PlayEffect(effectSet)
            : MissingSmokeAsync();
        UniTask animationTask = AnimationEffectManager.instance != null
            ? AnimationEffectManager.instance.PlayAnimationEffect(AnimationEffectType.Create, animationSet)
            : MissingAnimationAsync();

        await UniTask.WhenAll(smokeTask, animationTask);
    }

    void SwitchToSuccess()
    {
        GameObject current = _clayMeshDeformer != null ? _clayMeshDeformer.gameObject : null;
        _objectChanger.Switch(current, _sucessObject, false);
    }

    UniTask MissingSmokeAsync()
    {
        Debug.LogWarning("[SecondExperimentManager] SmokeEffectが見つかりません。", this);
        return UniTask.CompletedTask;
    }

    UniTask MissingAnimationAsync()
    {
        Debug.LogWarning("[SecondExperimentManager] AnimationEffectManagerが見つかりません。", this);
        return UniTask.CompletedTask;
    }

    async UniTask OnCompleteMeter()
    {
        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[SecondExperimentManager] DialogManagerが見つかりません。", this);
        }
        else
        {
            await DialogManager.instance.ShowDialog(DialogStep.Step2);
        }

        if (this == null)
        {
            return;
        }

        if (SceneTransitioner.instance == null)
        {
            Debug.LogWarning("[SecondExperimentManager] SceneTransitionerが見つかりません。", this);
            return;
        }

        await SceneTransitioner.instance.TransitionAsync(SceneNames.LastNightScene);
    }

    void Restart()
    {
        if (_clayMeshDeformer != null)
        {
            _clayMeshDeformer.Restart();
        }
    }
}

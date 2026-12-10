using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public enum FirstExperimentType
{
    Elevater, 
    Curve,
    Area
}

public class FirstExperimentPointer : PointBase
{
    UnityAction<FirstExperimentPointer> _onSelected;
    [field:SerializeField] public FirstExperimentType _type;
    [SerializeField] float _effectDuration;
    static bool _isProccessingEvent = false;
    public void Intialize(UnityAction<FirstExperimentPointer> onSelected)
    {
        _onSelected = onSelected;
        _isProccessingEvent = false;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        if (_isProccessingEvent)
        {
            return;
        }

        ChangePart().Forget();
    }

    async UniTaskVoid ChangePart()
    {
        _isProccessingEvent = true;
        var effectSet = new PlayEffectSet
        {
            Position = transform.position,
            Scale = new Vector3(3f, 3f, 3f),
            Index = GetInstanceID(),
            IsDesignate = true,
            Duration = _effectDuration
        };
        var animationSet = new PlayAnimationSet
        {
            Position = transform.position,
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

        if (this == null)
        {
            return;
        }

        _onSelected?.Invoke(this);
    }

    UniTask MissingSmokeAsync()
    {
        Debug.LogWarning("[FirstExperimentPointer] SmokeEffectが見つかりません。");
        return UniTask.CompletedTask;
    }

    UniTask MissingAnimationAsync()
    {
        Debug.LogWarning("[FirstExperimentPointer] AnimationEffectManagerが見つかりません。");
        return UniTask.CompletedTask;
    }

    public void StartEvent()
    {
        _isProccessingEvent = true;
    }

    public void EndEventAction()
    {
        _isProccessingEvent = false;
        ReleaseInactiveSelection();
        RefreshColor();
    }

    void ReleaseInactiveSelection()
    {
        if (interactionManager == null || !isSelected)
        {
            return;
        }

        var selecting = new List<UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor>(interactorsSelecting);
        foreach (var interactor in selecting)
        {
            if (!interactor.isSelectActive)
            {
                interactionManager.SelectExit(interactor, this);
            }
        }
    }
}

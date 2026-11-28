using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame;

public enum AnimationEffectType
{
    Create
}

public class AnimationEffectManager : SingletonMonoBehaviour<AnimationEffectManager>
{
    readonly List<AnimationEffectBase> _effects = new List<AnimationEffectBase>();

    public CreateAnimationEffect CreateAnimationEffect { get; private set; }

    public void Initialize()
    {
        if (_effects.Count > 0)
        {
            return;
        }

        CreateAnimationEffect = new CreateAnimationEffect();
        CreateAnimationEffect.Initialize();
        _effects.Add(CreateAnimationEffect);
    }

    AnimationEffectBase GetTargetEffect(AnimationEffectType type)
    {
        var targetEffect = default(AnimationEffectBase);
        switch (type)
        {
            case AnimationEffectType.Create:
                targetEffect = _effects.FirstOrDefault(effect => effect is CreateAnimationEffect);
                break;
            default:
                break;
        }
        return targetEffect;
    }

    bool IsRefererableEffect()
    {
        if (_effects.Count == 0)
        {
            Debug.Log("The effect isn't registerd!!");
            return false;
        }
        else return true;
    }

    public async UniTask PlayAnimationEffect(AnimationEffectType type, PlayAnimationSet set)
    {
        if (!IsRefererableEffect()) return;
        var targetEffect = GetTargetEffect(type);
        if (targetEffect == null) return;
        await targetEffect.PlayAnimationEffect(set);
    }

    public void StopAnimationEffect(AnimationEffectType type, StopAnimationEffectSet set)
    {
        if (!IsRefererableEffect()) return;
        var targetEffect = GetTargetEffect(type);
        if (targetEffect == null) return;
        targetEffect.StopAnimationEffect(set);
    }

    void Start()
    {
        Initialize();
    }
}

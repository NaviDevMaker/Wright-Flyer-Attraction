using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame;


public enum EffectType
{
    Point,
    Smoke,
    HuudouWind
}

public class EffectManager : SingletonMonoBehaviour<EffectManager>
{
    readonly List<EffectBase> _effects = new List<EffectBase>();

    public PointEffect PointEffect { get; private set; }
    public SmokeEffect SmokeEffect { get; private set; }
    public HuudouWindEffect HuudouWindEffect { get; private set; }

    public void Initialize()
    {
        if (_effects.Count > 0)
        {
            return;
        }

        PointEffect = new PointEffect();
        PointEffect.Initialize();
        _effects.Add(PointEffect);

        SmokeEffect = new SmokeEffect();
        SmokeEffect.Initialize();
        _effects.Add(SmokeEffect);

        HuudouWindEffect = new HuudouWindEffect();
        HuudouWindEffect.Initialize();
        _effects.Add(HuudouWindEffect);
    }

    EffectBase GetTargetEffect(EffectType type)
    {
        var targetEffect = default(EffectBase);
        switch (type)
        {
            case EffectType.Point:
                targetEffect = _effects.FirstOrDefault(effect => effect is PointEffect);
                break;
            case EffectType.Smoke:
                targetEffect = _effects.FirstOrDefault(effect => effect is SmokeEffect);
                break;
            case EffectType.HuudouWind:
                targetEffect = _effects.FirstOrDefault(effect => effect is HuudouWindEffect);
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
    public async UniTask PlayEffect(EffectType type,PlayEffectSet set)
    {
        if (!IsRefererableEffect()) return;
        var targetEffect = GetTargetEffect(type);
        if (targetEffect == null) return;
        await targetEffect.PlayEffect(set);
    }

    public void StopEffect(EffectType type,StopEffectSet set)
    {
        if (!IsRefererableEffect()) return;
        var targetEffect = GetTargetEffect(type);
        if (targetEffect == null) return;
        targetEffect.StopEffect(set);
    }
    void Start()
    {
        Initialize();
    }
}

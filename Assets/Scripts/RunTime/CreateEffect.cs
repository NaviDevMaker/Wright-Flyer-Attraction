using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

[Serializable]
public class CreateEffect
{
    [SerializeField, Min(0f)] float _duration = 1f;

    public async UniTask PlayAsync(Vector3 position, int index, UnityEngine.Object context)
    {
        string owner = context != null ? context.GetType().Name : "CreateEffect";
        var effectSet = new PlayEffectSet
        {
            Position = position,
            Scale = new Vector3(3f, 3f, 3f),
            Index = index,
            IsDesignate = true,
            Duration = _duration
        };
        var animationSet = new PlayAnimationSet
        {
            Position = position,
            Scale = new Vector3(2f, 2f, 2f),
            Index = index,
            IsDesignate = true,
            Duration = _duration
        };

        UniTask smokeTask = EffectManager.instance != null && EffectManager.instance.SmokeEffect != null
            ? EffectManager.instance.SmokeEffect.PlayEffect(effectSet)
            : MissingSmokeAsync(owner, context);
        UniTask animationTask = AnimationEffectManager.instance != null
            ? AnimationEffectManager.instance.PlayAnimationEffect(AnimationEffectType.Create, animationSet)
            : MissingAnimationAsync(owner, context);

        await UniTask.WhenAll(smokeTask, animationTask);
    }

    static UniTask MissingSmokeAsync(string owner, UnityEngine.Object context)
    {
        Debug.LogWarning($"[{owner}] SmokeEffectが見つかりません。", context);
        return UniTask.CompletedTask;
    }

    static UniTask MissingAnimationAsync(string owner, UnityEngine.Object context)
    {
        Debug.LogWarning($"[{owner}] AnimationEffectManagerが見つかりません。", context);
        return UniTask.CompletedTask;
    }
}

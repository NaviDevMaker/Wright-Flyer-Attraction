using Cysharp.Threading.Tasks;
using UnityEngine;

public class CreateAnimationEffect : AnimationEffectBase
{
    const float SwingSpeed = Mathf.PI;

    protected override string PrefabResourcePath => "Animations/CreateAnimation";

    protected override async UniTask StartAnimation(PlayAnimationSet set)
    {
        if (_prefab == null)
        {
            return;
        }

        GameObject instance = set.IsDesignate
            ? Object.Instantiate(_prefab, set.Position, Quaternion.identity)
            : Object.Instantiate(_prefab);
        if (set.IsDesignate)
        {
            instance.transform.localScale = set.Scale;
        }

        _playingAnimations[set.Index] = instance;

        float elapsed = 0f;
        if (set.IsLoop)
        {
            while (instance != null)
            {
                elapsed += Time.deltaTime;
                instance.transform.localRotation = Quaternion.Euler(0f, 0f, PendulumAngle(elapsed));
                await UniTask.Yield(PlayerLoopTiming.Update);
            }

            return;
        }

        float duration = Mathf.Max(set.Duration, 0f);
        if (duration <= 0f)
        {
            return;
        }

        while (elapsed < duration)
        {
            if (instance == null)
            {
                return;
            }

            elapsed += Time.deltaTime;
            instance.transform.localRotation = Quaternion.Euler(0f, 0f, PendulumAngle(elapsed));
            await UniTask.Yield(PlayerLoopTiming.Update);
        }
    }

    static float PendulumAngle(float elapsed)
    {
        return -45f + Mathf.Cos(elapsed * SwingSpeed) * 45f;
    }
}

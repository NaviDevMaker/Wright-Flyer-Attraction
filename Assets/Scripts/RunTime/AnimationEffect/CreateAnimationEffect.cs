using Cysharp.Threading.Tasks;
using UnityEngine;

public class CreateAnimationEffect : AnimationEffectBase
{
    const float SwingSpeed = Mathf.PI　*　2f;
    const float DefaultDuration = 1f;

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
        Vector3 completedPosition = instance.transform.position;
        int creatingIndex = 0;
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySE(SEType.Creating, instance.transform.position, out creatingIndex);
        }

        try
        {
            float elapsed = 0f;
            if (set.IsLoop)
            {
                while (instance != null)
                {
                    elapsed += Time.deltaTime;
                    ApplySwing(instance, elapsed);
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                }

                return;
            }

            float duration = set.Duration > 0f ? set.Duration : DefaultDuration;
            while (elapsed < duration)
            {
                if (instance == null)
                {
                    return;
                }

                elapsed += Time.deltaTime;
                ApplySwing(instance, elapsed);
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            }
        }
        finally
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopSE(creatingIndex, SEType.Creating);
            }

            if (!set.IsLoop)
            {
                StopAnimationEffect(new StopAnimationEffectSet { Index = set.Index });
            }
        }

        PlayCompletedSeAsync(completedPosition).Forget();
    }

    async UniTaskVoid PlayCompletedSeAsync(Vector3 position)
    {
        int completedIndex = 0;
        try
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySE(SEType.Completed, position, out completedIndex);
            }

            await UniTask.Delay(System.TimeSpan.FromSeconds(3f));
        }
        finally
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopSE(completedIndex, SEType.Completed);
            }
        }
    }

    static void ApplySwing(GameObject instance, float elapsed)
    {
        if (instance == null)
        {
            return;
        }

        instance.transform.localRotation = Quaternion.Euler(0f, 0f, PendulumAngle(elapsed));
    }

    static float PendulumAngle(float elapsed)
    {
        return -45f + Mathf.Cos(elapsed * SwingSpeed) * 45f;
    }
}

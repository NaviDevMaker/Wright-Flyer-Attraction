using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayAnimationSet
{
    public Vector3 Position { get; set; }
    public Vector3 Scale { get; set; }
    public int Index { get; set; }
    public bool IsLoop { get; set; }
    public bool IsDesignate { get; set; } = false;
    public float Duration { get; set; }
}

public class StopAnimationEffectSet
{
    public int Index { get; set; }
}

public abstract class AnimationEffectBase
{
    protected readonly Dictionary<int, GameObject> _playingAnimations = new Dictionary<int, GameObject>();
    protected GameObject _prefab;

    protected abstract string PrefabResourcePath { get; }

    public virtual void Initialize()
    {
        _prefab = Resources.Load<GameObject>(PrefabResourcePath);
        if (_prefab == null)
        {
            Debug.LogWarning($"[AnimationEffectBase] プレファブを読み込めませんでした: Resources/{PrefabResourcePath}");
        }
    }

    public async UniTask PlayAnimationEffect(PlayAnimationSet set)
    {
        if (set == null)
        {
            return;
        }

        StopAnimationEffect(new StopAnimationEffectSet { Index = set.Index });
        await StartAnimation(set);
    }

    public void StopAnimationEffect(StopAnimationEffectSet set)
    {
        if (set == null)
        {
            return;
        }

        if (!_playingAnimations.TryGetValue(set.Index, out GameObject instance))
        {
            return;
        }

        _playingAnimations.Remove(set.Index);
        if (instance != null)
        {
            Object.Destroy(instance);
        }
    }

    protected abstract UniTask StartAnimation(PlayAnimationSet set);
}

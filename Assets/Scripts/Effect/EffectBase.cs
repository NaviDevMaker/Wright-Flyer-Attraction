using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;


public class PlayEffectSet
{
    public Vector3 Position { get; set; }
    public Vector3 Scale { get; set; }
    public int Index { get; set; }
    public bool IsLoop { get; set; }
    public bool IsDesignate { get; set; } = false;
    public float Duration { get; set; } = 0f;
}

public class StopEffectSet
{
    public int Index { get; set; }

}

public abstract class EffectBase
{
   

    readonly Dictionary<int, GameObject> _playingEffects = new Dictionary<int, GameObject>();
    GameObject _prefab;

    protected abstract string PrefabResourcePath { get; }

    protected virtual Vector3 SpawnPositionOffset => Vector3.zero;

    public virtual void Initialize()
    {
        _prefab = Resources.Load<GameObject>(PrefabResourcePath);
        if (_prefab == null)
        {
            Debug.LogWarning($"[EffectBase] プレファブを読み込めませんでした: Resources/{PrefabResourcePath}");
        }
    }

    public async UniTask PlayEffect(PlayEffectSet set)
    {
        if (set == null || _prefab == null)
        {
            return;
        }
        var stopSet = new StopEffectSet {Index= set.Index };
        StopEffect(stopSet);

        GameObject instance = set.IsDesignate
            ? UnityEngine.Object.Instantiate(_prefab, set.Position + SpawnPositionOffset, _prefab.transform.rotation)
            : UnityEngine.Object.Instantiate(_prefab);
        if (set.IsDesignate)
        {
            instance.transform.localScale = set.Scale;
        }

        ParticleSystem particle = instance.GetComponent<ParticleSystem>();
        if (particle == null)
        {
            particle = instance.GetComponentInChildren<ParticleSystem>();
        }

        if (particle != null)
        {
            ParticleSystem.MainModule main = particle.main;
            if (set.IsDesignate)
            {
                main.loop = set.IsLoop;
            }
            if (set.Duration > 0f)
            {
                main.duration = set.Duration;
            }
            particle.Play();
            _playingEffects[set.Index] = instance;

            if (!main.loop)
            {
                float seconds = main.duration;
                if (seconds > 0f)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(seconds));
                }
            }

            return;
        }

        _playingEffects[set.Index] = instance;
    }

    public void StopEffect(StopEffectSet set)
    {
        var index = set.Index;
        if (!_playingEffects.TryGetValue(index, out GameObject instance))
        {
            return;
        }

        _playingEffects.Remove(index);
        if (instance == null)
        {
            return;
        }

        ParticleSystem particle = instance.GetComponent<ParticleSystem>();
        if (particle == null)
        {
            particle = instance.GetComponentInChildren<ParticleSystem>();
        }

        if (particle != null)
        {
            particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        UnityEngine.Object.Destroy(instance);
    }
}

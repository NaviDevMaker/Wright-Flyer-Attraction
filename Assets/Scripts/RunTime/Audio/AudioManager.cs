using System.Collections.Generic;
using UnityEngine;
using WrightFliyer.OutoGame;

public class AudioManager : SingletonMonoBehaviour<AudioManager>
{
    const int SeSourceCount = 10;
    const float BgmSpatialBlend = 0f;
    const float SeSpatialBlend = 0.35f;

    [SerializeField] SEDatabase _seDatabase;
    [SerializeField] BGMDatabase _bgmDatabase;

    readonly List<AudioSource> _seSources = new();
    readonly List<AudioSource> _bgmSources = new();

    BGMType _playingBgm;
    bool _hasPlayingBgm;

    protected override void Awake()
    {
        base.Awake();
        if (instance != this)
        {
            return;
        }

        Initialize();
    }

    void Initialize()
    {
        _bgmSources.Add(CreateSource("BGM", BgmSpatialBlend));
        for (int i = 0; i < SeSourceCount; i++)
        {
            _seSources.Add(CreateSource($"SE{i}", SeSpatialBlend));
        }
    }

    public void PlaySE(SEType type, Vector3 position)
    {
        if (_seDatabase == null)
        {
            Debug.LogWarning("[AudioManager] SEDatabaseがありません。", this);
            return;
        }

        AudioClip clip = _seDatabase.GetClip(type);
        if (clip == null)
        {
            return;
        }

        AudioSource source = FindIdleSeSource();
        source.transform.position = position;
        source.spatialBlend = SeSpatialBlend;
        source.clip = clip;
        source.pitch = _seDatabase.GetSpeed(type);
        source.loop = false;
        source.Play();
    }

    public void PlayBGM(BGMType type)
    {
        if (_bgmDatabase == null)
        {
            Debug.LogWarning("[AudioManager] BGMDatabaseがありません。", this);
            return;
        }

        AudioClip clip = _bgmDatabase.GetClip(type);
        if (clip == null || _bgmSources.Count == 0)
        {
            return;
        }

        AudioSource source = _bgmSources[0];
        source.spatialBlend = BgmSpatialBlend;
        source.clip = clip;
        source.pitch = _bgmDatabase.GetSpeed(type);
        source.loop = _bgmDatabase.GetIsLoop(type);
        source.Play();
        _playingBgm = type;
        _hasPlayingBgm = true;
    }

    public void StopBGM(BGMType type)
    {
        if (!_hasPlayingBgm || _playingBgm != type || _bgmSources.Count == 0)
        {
            return;
        }

        _bgmSources[0].Stop();
        _hasPlayingBgm = false;
    }

    AudioSource FindIdleSeSource()
    {
        for (int i = 0; i < _seSources.Count; i++)
        {
            AudioSource source = _seSources[i];
            if (source != null && !source.isPlaying)
            {
                return source;
            }
        }

        AudioSource created = CreateSource($"SE{_seSources.Count}", SeSpatialBlend);
        _seSources.Add(created);
        return created;
    }

    AudioSource CreateSource(string sourceName, float spatialBlend)
    {
        var sourceObject = new GameObject(sourceName);
        sourceObject.transform.SetParent(transform, false);
        AudioSource source = sourceObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = spatialBlend;
        return source;
    }
}

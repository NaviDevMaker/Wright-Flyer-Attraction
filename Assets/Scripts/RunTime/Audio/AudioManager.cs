using System.Collections.Generic;
using UnityEngine;
using WrightFliyer.OutoGame;

public class AudioManager : SingletonMonoBehaviour<AudioManager>
{
    const int SeSourceCount = 10;
    const float BgmSpatialBlend = 0f;

    [SerializeField] SEDatabase _seDatabase;
    [SerializeField] BGMDatabase _bgmDatabase;

    readonly List<AudioSource> _seSources = new();
    readonly List<AudioSource> _bgmSources = new();
    readonly Dictionary<int, AudioSource> _playingSeSources = new();
    readonly Dictionary<int, SEType> _playingSeTypes = new();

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
        float seSpatialBlend = _seDatabase != null ? _seDatabase.SpatialBlend : 0f;
        for (int i = 0; i < SeSourceCount; i++)
        {
            _seSources.Add(CreateSource($"SE{i}", seSpatialBlend));
        }
    }

    public void PlaySE(SEType type, Vector3 position, out int index)
    {
        index = 0;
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
        source.spatialBlend = _seDatabase.SpatialBlend;
        source.clip = clip;
        source.pitch = _seDatabase.GetSpeed(type);
        source.volume = _seDatabase.GetVolume(type);
        source.loop = _seDatabase.GetIsLoop(type);
        source.Play();

        index = source.GetInstanceID();
        _playingSeSources[index] = source;
        _playingSeTypes[index] = type;
    }

    public void StopSE(int index, SEType type)
    {
        if (!_playingSeTypes.TryGetValue(index, out SEType playingType) || playingType != type)
        {
            return;
        }

        if (_playingSeSources.TryGetValue(index, out AudioSource source) && source != null)
        {
            source.Stop();
        }

        _playingSeSources.Remove(index);
        _playingSeTypes.Remove(index);
    }

    public void SetSEPosition(int index, SEType type, Vector3 position)
    {
        if (!_playingSeTypes.TryGetValue(index, out SEType playingType) || playingType != type)
        {
            return;
        }

        if (_playingSeSources.TryGetValue(index, out AudioSource source) && source != null)
        {
            source.transform.position = position;
        }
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
        source.volume = _bgmDatabase.GetVolume(type);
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

        float seSpatialBlend = _seDatabase != null ? _seDatabase.SpatialBlend : 0f;
        AudioSource created = CreateSource($"SE{_seSources.Count}", seSpatialBlend);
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

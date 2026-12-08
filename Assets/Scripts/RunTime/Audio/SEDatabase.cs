using UnityEngine;

public enum SEType
{
    Walk,
    Creating,
    Typing,
    LastFlight,
    Grider,
    Completed,
    Think,
    Discover,
    Happiness,
    Surprise,
    ZuudouZixtuken
}

[CreateAssetMenu(fileName = "SEDatabase", menuName = "Audio/SEDatabase")]
public class SEDatabase : AudioBaseDatabase<SEData, SEType>
{
    [SerializeField, Range(0f, 1f)] float _spatialBlend = 0.35f;

    public float SpatialBlend => _spatialBlend;

    public AudioClip GetClip(SEType type)
    {
        SEData data = Find(type);
        if (data == null || data.Clips == null || data.Clips.Count == 0)
        {
            Debug.LogWarning($"[SEDatabase] {type} のクリップがありません。", this);
            return null;
        }

        int index = Random.Range(0, data.Clips.Count);
        return data.Clips[index];
    }

    protected override bool Matches(SEData data, SEType type)
    {
        return data.SEType == type;
    }
}

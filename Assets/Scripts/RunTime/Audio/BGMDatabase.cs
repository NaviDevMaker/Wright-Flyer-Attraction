using UnityEngine;

public enum BGMType
{
    Wind,
}

[CreateAssetMenu(fileName = "BGMDatabase", menuName = "Audio/BGMDatabase")]
public class BGMDatabase : AudioBaseDatabase<BGMData, BGMType>
{
    public AudioClip GetClip(BGMType type)
    {
        BGMData data = Find(type);
        if (data == null || data.Clip == null)
        {
            Debug.LogWarning($"[BGMDatabase] {type} のクリップがありません。", this);
            return null;
        }

        return data.Clip;
    }

    protected override bool Matches(BGMData data, BGMType type)
    {
        return data.BGMType == type;
    }
}

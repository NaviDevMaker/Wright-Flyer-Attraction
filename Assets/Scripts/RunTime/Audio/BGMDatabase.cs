using UnityEngine;

public enum BGMType
{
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

    public bool GetIsLoop(BGMType type)
    {
        BGMData data = Find(type);
        if (data == null)
        {
            Debug.LogWarning($"[BGMDatabase] {type} のデータがありません。", this);
            return false;
        }

        return data.IsLoop;
    }

    protected override bool Matches(BGMData data, BGMType type)
    {
        return data.BGMType == type;
    }
}

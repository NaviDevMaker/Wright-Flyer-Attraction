using System.Collections.Generic;
using UnityEngine;

public abstract class AudioBaseDatabase<TData, TType> : ScriptableObject where TData : AudioBaseData
{
    [SerializeField] List<TData> _dataList = new();

    protected TData Find(TType type)
    {
        for (int i = 0; i < _dataList.Count; i++)
        {
            TData data = _dataList[i];
            if (data != null && Matches(data, type))
            {
                return data;
            }
        }

        return null;
    }

    protected abstract bool Matches(TData data, TType type);

    public float GetSpeed(TType type)
    {
        TData data = Find(type);
        if (data == null)
        {
            Debug.LogWarning($"[{GetType().Name}] {type} のデータがありません。", this);
            return 1f;
        }

        return data.Speed;
    }

    public float GetVolume(TType type)
    {
        TData data = Find(type);
        if (data == null)
        {
            Debug.LogWarning($"[{GetType().Name}] {type} のデータがありません。", this);
            return 1f;
        }

        return data.Volume;
    }

    public bool GetIsLoop(TType type)
    {
        TData data = Find(type);
        if (data == null)
        {
            Debug.LogWarning($"[{GetType().Name}] {type} のデータがありません。", this);
            return false;
        }

        return data.IsLoop;
    }
}

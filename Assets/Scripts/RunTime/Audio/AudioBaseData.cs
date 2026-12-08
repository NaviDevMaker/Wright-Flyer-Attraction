using UnityEngine;

public abstract class AudioBaseData : ScriptableObject
{
    [field: SerializeField]
    [field: Range(-3f, 3f)]
    public float Speed { get; private set; } = 1f;

    [field: SerializeField]
    [field: Range(0f, 1f)]
    public float Volume { get; private set; } = 1f;

    [field: SerializeField] public bool IsLoop { get; private set; }
}

using UnityEngine;

public abstract class AudioBaseData : ScriptableObject
{
    [field: SerializeField]
    [field: Range(-3f, 3f)]
    public float Speed { get; private set; } = 1f;
}

using UnityEngine;

public enum TriggerType
{
    Distance,
    Start
}

public class EventData : ScriptableObject
{
    [field: SerializeField] public TriggerType TriggerType { get; private set; }
}

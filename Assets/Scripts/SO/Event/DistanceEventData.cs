using UnityEngine;

[CreateAssetMenu(fileName = "DistanceEventData", menuName = "Scriptable Objects/DistanceEventData")]
public class DistanceEventData : EventData
{
    [field: SerializeField] public GameObject targetObj { get; private set; }
    [field: SerializeField] public float _amplitude { get; private set; }
    [field: SerializeField] public float _speed { get; private set; }
}

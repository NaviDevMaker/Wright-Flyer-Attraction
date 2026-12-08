using UnityEngine;

[CreateAssetMenu(fileName = "BGMData", menuName = "Audio/BGMData")]
public class BGMData : AudioBaseData
{
    [field: SerializeField] public BGMType BGMType { get; private set; }
    [field: SerializeField] public AudioClip Clip { get; private set; }
}

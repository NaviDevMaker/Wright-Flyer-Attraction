using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SEData", menuName = "Audio/SEData")]
public class SEData : AudioBaseData
{
    [field: SerializeField] public SEType SEType { get; private set; }
    [field: SerializeField] public List<AudioClip> Clips { get; private set; }
}

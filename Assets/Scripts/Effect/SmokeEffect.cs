using UnityEngine;

public class SmokeEffect : EffectBase
{
    protected override string PrefabResourcePath => "Effects/SmokeEffect";

    protected override Vector3 SpawnPositionOffset => new Vector3(0f, 0f, -1f);
}

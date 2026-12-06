using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class DirectionalLightBehaviour : MonoBehaviour
{
    [SerializeField, Min(0f)] float _duration = 1f;
    [SerializeField] float _targetIntensity = 1f;

    Light _light;

    void Awake()
    {
        _light = GetComponent<Light>();
    }

    public async UniTask RaiseIntensityAsync(CancellationToken token)
    {
        if (_light == null)
        {
            _light = GetComponent<Light>();
        }

        if (_light == null)
        {
            Debug.LogWarning("[DirectionalLightBehaviour] Lightがありません。", this);
            return;
        }

        float start = _light.intensity;
        float duration = Mathf.Max(_duration, 0f);
        if (duration <= 0f)
        {
            _light.intensity = _targetIntensity;
            return;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _light.intensity = Mathf.Lerp(start, _targetIntensity, t);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        _light.intensity = _targetIntensity;
    }
}

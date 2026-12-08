using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class LastFlightGriderController : MonoBehaviour
    {
        [SerializeField, Min(0f)] float _flightTime = 12f;
        [SerializeField, Min(0f)] float _flightDistance = 36.5f;
        [SerializeField, Min(0f)] float _flightHeight = 3f;

        Vector3 _startPosition;
        Vector3 _forward;
        bool _isFlying;

        public float FlightTime => _flightTime;
        public float FlightDistance => _flightDistance;
        public float FlightHeight => _flightHeight;
        public bool IsFlying => _isFlying;

        public async UniTask StartFlight()
        {
            if (_isFlying)
            {
                return;
            }

            _isFlying = true;
            _startPosition = transform.position;
            _forward = transform.forward;
            _forward.y = 0f;
            if (_forward.sqrMagnitude < 0.0001f)
            {
                _forward = Vector3.forward;
            }

            _forward.Normalize();

            float duration = _flightTime;
            CancellationToken token = destroyCancellationToken;
            float elapsed = 0f;
            int lastFlightIndex = 0;
            try
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySE(SEType.LastFlight, transform.position, out lastFlightIndex);
                }

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                    ApplyFlightPose(t);
                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.SetSEPosition(lastFlightIndex, SEType.LastFlight, transform.position);
                    }

                    if (t >= 1f)
                    {
                        break;
                    }

                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                }

                ApplyFlightPose(1f);
                _isFlying = false;
            }
            finally
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.StopSE(lastFlightIndex, SEType.LastFlight);
                }
            }
        }

        void ApplyFlightPose(float t)
        {
            float height = 4f * _flightHeight * t * (1f - t);
            Vector3 position = _startPosition + _forward * (_flightDistance * t);
            position.y = _startPosition.y + height;
            transform.position = position;
        }
    }
}

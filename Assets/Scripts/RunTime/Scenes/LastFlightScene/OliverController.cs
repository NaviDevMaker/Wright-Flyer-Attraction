using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class OliverController : ContolleBase<OliverController>
    {
        [SerializeField] string _walkParameter = "IsWalking";
        [SerializeField] string _happinessState = "Happiness";
        [SerializeField] string _thinkState = "Think";
        [SerializeField, Min(0f)] float _moveSpeed = 1.2f;
        [SerializeField, Min(0f)] float _stopDistance = 1.5f;

        Transform _grider;
        bool _lookAtGrider;

        public Transform Grider => _grider;

        public void SetGrider(Transform grider)
        {
            _grider = grider;
        }

        public void PlayHappiness()
        {
            ControllerMotion.PlayWithSe(Animator, transform, _happinessState, SEType.Happiness, destroyCancellationToken);
        }

        public void PlayThink()
        {
            ControllerMotion.PlayWithSe(Animator, transform, _thinkState, SEType.Think, destroyCancellationToken);
            if (_grider == null)
            {
                Debug.LogWarning("[OliverController] グライダーがありません。", this);
                return;
            }

            _lookAtGrider = true;
        }

        public void StopLookAtGrider()
        {
            _lookAtGrider = false;
        }

        protected override void Update()
        {
            base.Update();
            if (!_lookAtGrider || _grider == null)
            {
                return;
            }

            LastFlightMotion.FaceYaw(transform, _grider.position);
        }

        public UniTask WalkFacingPlayerAsync(Transform player)
        {
            return LastFlightMotion.WalkFacingAsync(
                transform,
                Animator,
                _walkParameter,
                player,
                _moveSpeed,
                _stopDistance,
                destroyCancellationToken);
        }
    }
}

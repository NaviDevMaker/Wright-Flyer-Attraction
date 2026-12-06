using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class WilburController : ContolleBase<WilburController>
    {
        [SerializeField] string _happinessState = "Happiness";
        [SerializeField] string _thinkState = "Think";

        Transform _grider;
        bool _lookAtGrider;

        public Transform Grider => _grider;

        public void SetGrider(Transform grider)
        {
            _grider = grider;
        }

        public void PlayHappiness()
        {
            ControllerMotion.Play(Animator, _happinessState);
        }

        public void PlayThink()
        {
            ControllerMotion.Play(Animator, _thinkState);
            if (_grider == null)
            {
                Debug.LogWarning("[WilburController] グライダーがありません。", this);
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
    }
}

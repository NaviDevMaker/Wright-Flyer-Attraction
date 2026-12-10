using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class WilburController : ContolleBase<WilburController>
    {
        [SerializeField] string _happinessState = "Happiness";
        [SerializeField] string _thinkState = "Think";

        bool _preservePitchUntilThink;
        bool _thinkWasPlaying;
        Quaternion _modelPitch = Quaternion.identity;

        public void PlayHappiness()
        {
            ControllerMotion.PlayWithSe(Animator, transform, _happinessState, SEType.Happiness, destroyCancellationToken);
        }

        public void PlayThink()
        {
            CacheModelPitch();
            _preservePitchUntilThink = true;
            ControllerMotion.PlayWithSe(Animator, transform, _thinkState, SEType.Think, destroyCancellationToken);
        }

        void LateUpdate()
        {
            UpdateThinkPitchHold();
            if (!IsPitchHeld())
            {
                return;
            }

            KeepModelPitch();
        }

        void UpdateThinkPitchHold()
        {
            if (IsPlayingThink())
            {
                _thinkWasPlaying = true;
                _preservePitchUntilThink = false;
                return;
            }

            if (!_thinkWasPlaying)
            {
                return;
            }

            _thinkWasPlaying = false;
            _preservePitchUntilThink = false;
        }

        bool IsPitchHeld()
        {
            return _preservePitchUntilThink || IsPlayingThink();
        }

        bool IsPlayingThink()
        {
            if (Animator == null || string.IsNullOrEmpty(_thinkState))
            {
                return false;
            }

            if (Animator.GetCurrentAnimatorStateInfo(0).IsName(_thinkState))
            {
                return true;
            }

            return Animator.IsInTransition(0) && Animator.GetNextAnimatorStateInfo(0).IsName(_thinkState);
        }

        void CacheModelPitch()
        {
            float pitch = Mathf.DeltaAngle(0f, transform.localEulerAngles.x);
            _modelPitch = Quaternion.Euler(pitch, 0f, 0f);
        }

        void KeepModelPitch()
        {
            Vector3 euler = transform.localEulerAngles;
            float pitch = _modelPitch.eulerAngles.x;
            transform.localRotation = Quaternion.Euler(pitch, euler.y, euler.z);
        }
    }
}

using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastNight
{
    public class WilburController : ContolleBase<WilburController>
    {
        [SerializeField] string _holdHeadState = "HoldHead";
        [SerializeField] string _discoverState = "Discover";
        [SerializeField] string _tapShoulderState = "TapShoulder";
        [SerializeField] string _walkParameter = "IsWalking";
        [SerializeField, Min(0f)] float _moveSpeed = 1.2f;
        [SerializeField, Min(0f)] float _stopDistance = 1.2f;

        public void PlayHoldHead()
        {
            LastNightMotion.Play(Animator, _holdHeadState);
        }

        public UniTask PlayDiscoverAsync()
        {
            return LastNightMotion.PlayAndWaitWithSeAsync(Animator, transform, _discoverState, SEType.Discover, destroyCancellationToken);
        }

        public async UniTask WalkToPlayerAndTapAsync(Transform player)
        {
            await LastNightMotion.WalkFacingAsync(
                transform,
                Animator,
                _walkParameter,
                player,
                _moveSpeed,
                _stopDistance,
                destroyCancellationToken,
                isRealGround: false);
            await LastNightMotion.PlayAndWaitAsync(Animator, _tapShoulderState, destroyCancellationToken);
        }
    }
}

using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastNight
{
    public class OliverController : ContolleBase<OliverController>
    {
        [SerializeField] string _surpriseState = "Surprise";
        [SerializeField] string _walkParameter = "IsWalking";
        [SerializeField, Min(0f)] float _moveSpeed = 1.2f;
        [SerializeField, Min(0f)] float _stopDistance = 1.5f;

        public UniTask WalkFacingPlayerAsync(Transform player)
        {
            return LastNightMotion.WalkFacingAsync(
                transform,
                Animator,
                _walkParameter,
                player,
                _moveSpeed,
                _stopDistance,
                destroyCancellationToken,
                isRealGround:false);
        }

        public UniTask PlaySurpriseAsync()
        {
            return LastNightMotion.PlayAndWaitWithSeAsync(Animator, transform, _surpriseState, SEType.Surprise, destroyCancellationToken);
        }
    }
}

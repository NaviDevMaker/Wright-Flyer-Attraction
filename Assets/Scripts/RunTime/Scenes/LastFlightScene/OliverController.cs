using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class OliverController : ContolleBase<OliverController>
    {
        [SerializeField] string _walkParameter = "IsWalking";
        [SerializeField] string _happinessState = "Happiness";
        [SerializeField, Min(0f)] float _moveSpeed = 1.2f;
        [SerializeField, Min(0f)] float _stopDistance = 1.5f;

        public void PlayHappiness()
        {
            ControllerMotion.Play(Animator, _happinessState);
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

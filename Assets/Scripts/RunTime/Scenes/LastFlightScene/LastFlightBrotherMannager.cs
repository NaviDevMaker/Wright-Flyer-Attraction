using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class LastFlightBrotherMannager : BrotherMannager
    {
        [SerializeField] WilburController _wilburController;
        [SerializeField] OliverController _oliverController;

        public WilburController WilburController => _wilburController;
        public OliverController OliverController => _oliverController;

        protected override async UniTask FirstBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[LastFlightBrotherMannager] OliverControllerがアサインされていません。", this);
                return;
            }

            Transform player = FindPlayer();
            if (player == null)
            {
                return;
            }

            await _oliverController.WalkFacingPlayerAsync(player);
        }

        protected override UniTask ThirdBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[LastFlightBrotherMannager] OliverControllerがアサインされていません。", this);
            }
            else
            {
                _oliverController.PlayHappiness();
            }

            if (_wilburController == null)
            {
                Debug.LogWarning("[LastFlightBrotherMannager] WilburControllerがアサインされていません。", this);
            }
            else
            {
                _wilburController.PlayHappiness();
            }

            return UniTask.CompletedTask;
        }
    }
}

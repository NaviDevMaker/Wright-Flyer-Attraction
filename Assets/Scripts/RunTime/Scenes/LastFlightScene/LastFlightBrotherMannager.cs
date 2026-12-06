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

        public void SetGrider(Transform grider)
        {
            if (_wilburController != null)
            {
                _wilburController.SetGrider(grider);
            }

            if (_oliverController != null)
            {
                _oliverController.SetGrider(grider);
            }
        }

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

        protected override UniTask SecondBehaviour()
        {
            PlayThink(_wilburController, "WilburController");
            PlayThink(_oliverController, "OliverController");
            return UniTask.CompletedTask;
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

        void PlayThink(WilburController controller, string controllerName)
        {
            if (controller == null)
            {
                Debug.LogWarning($"[LastFlightBrotherMannager] {controllerName}がアサインされていません。", this);
                return;
            }

            controller.PlayThink();
        }

        void PlayThink(OliverController controller, string controllerName)
        {
            if (controller == null)
            {
                Debug.LogWarning($"[LastFlightBrotherMannager] {controllerName}がアサインされていません。", this);
                return;
            }

            controller.PlayThink();
        }

        public void StopLookAtGrider()
        {
            if (_wilburController != null)
            {
                _wilburController.StopLookAtGrider();
            }

            if (_oliverController != null)
            {
                _oliverController.StopLookAtGrider();
            }
        }
    }
}

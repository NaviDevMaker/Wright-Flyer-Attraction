using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastNight
{
    public class LastNightBrotherMannager : BrotherMannager
    {
        [SerializeField] WilburController _wilburController;
        [SerializeField] OliverController _oliverController;

        public WilburController WilburController => _wilburController;
        public OliverController OliverController => _oliverController;

        protected override UniTask FirstBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[LastNightBrotherMannager] WilburControllerがアサインされていません。", this);
                return UniTask.CompletedTask;
            }

            _wilburController.PlayHoldHead();
            return UniTask.CompletedTask;
        }

        protected override async UniTask SecondBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[LastNightBrotherMannager] OliverControllerがアサインされていません。", this);
                return;
            }

            Transform player = FindPlayer();
            if (player == null)
            {
                return;
            }

            await _oliverController.WalkFacingPlayerAsync(player);
        }

        protected override async UniTask ThirdBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[LastNightBrotherMannager] OliverControllerがアサインされていません。", this);
                return;
            }

            await _oliverController.PlaySurpriseAsync();
        }

        protected override async UniTask FouthBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[LastNightBrotherMannager] WilburControllerがアサインされていません。", this);
                return;
            }

            await _wilburController.PlayDiscoverAsync();
        }

        protected override async UniTask LastBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[LastNightBrotherMannager] WilburControllerがアサインされていません。", this);
                return;
            }

            Transform player = FindPlayer();
            if (player == null)
            {
                return;
            }

            await _wilburController.WalkToPlayerAndTapAsync(player);
        }
    }
}

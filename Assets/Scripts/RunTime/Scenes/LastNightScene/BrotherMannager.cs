using Cysharp.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEngine;

namespace WrightFliyer.InGame.LastNight
{
    public class BrotherMannager : MonoBehaviour
    {
        [SerializeField] WilburController _wilburController;
        [SerializeField] OliverController _oliverController;

        public WilburController WilburController => _wilburController;
        public OliverController OliverController => _oliverController;

        public UniTask ChangeBehaviour(DialogStep currentStep)
        {
            return currentStep switch
            {
                DialogStep.Step1 => FirstBehaviour(),
                DialogStep.Step2 => SecondBehaviour(),
                DialogStep.Step3 => ThirdBehaviour(),
                DialogStep.Step4 => FouthBehaviour(),
                DialogStep.Step5 => LastBehaviour(),
                _ => UniTask.CompletedTask,
            };
        }

        UniTask FirstBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[BrotherMannager] WilburControllerがアサインされていません。", this);
                return UniTask.CompletedTask;
            }

            _wilburController.PlayHoldHead();
            return UniTask.CompletedTask;
        }

        async UniTask SecondBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[BrotherMannager] OliverControllerがアサインされていません。", this);
                return;
            }

            Transform player = FindPlayer();
            if (player == null)
            {
                return;
            }

            await _oliverController.WalkFacingPlayerAsync(player);
        }

        async UniTask ThirdBehaviour()
        {
            if (_oliverController == null)
            {
                Debug.LogWarning("[BrotherMannager] OliverControllerがアサインされていません。", this);
                return;
            }

            await _oliverController.PlaySurpriseAsync();
        }

        async UniTask FouthBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[BrotherMannager] WilburControllerがアサインされていません。", this);
                return;
            }

            await _wilburController.PlayDiscoverAsync();
        }

        async UniTask LastBehaviour()
        {
            if (_wilburController == null)
            {
                Debug.LogWarning("[BrotherMannager] WilburControllerがアサインされていません。", this);
                return;
            }

            Transform player = FindPlayer();
            if (player == null)
            {
                return;
            }

            await _wilburController.WalkToPlayerAndTapAsync(player);
        }

        Transform FindPlayer()
        {
            XROrigin origin = XROriginProvider.instance.Origin;
            if (origin == null)
            {
                Debug.LogWarning("[BrotherMannager] プレイヤーが見つかりません。", this);
                return null;
            }

            return origin.transform;
        }
    }
}

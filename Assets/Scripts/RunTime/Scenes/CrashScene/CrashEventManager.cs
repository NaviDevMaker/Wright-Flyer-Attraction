using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class CrashEventManager : MonoBehaviour
{
    [SerializeField] CrashBrotherManager _crashBrotherManager;
    [SerializeField] CrashGrider _crashGrider;

    void Awake()
    {
        if (_crashBrotherManager == null || _crashGrider == null)
        {
            Debug.LogWarning("[CrashEventManager] CrashBrotherManagerかCrashGriderがアサインされていません。");
            return;
        }

        _crashBrotherManager.Initialize(() => _crashGrider._currentNormalizedPos);
    }

    public async UniTask StartClashEvent()
    {
        if (_crashBrotherManager == null)
        {
            Debug.LogWarning("[CrashEventManager] CrashBrotherManagerがアサインされていません。");
            return;
        }

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[CrashEventManager] DialogManagerが見つかりません。");
            return;
        }

        await DialogManager.instance.ShowDialog(DialogStep.Step1);
        if (_crashGrider == null)
        {
            Debug.LogWarning("[CrashEventManager] CrashGriderがアサインされていません。");
        }
        else
        {
            _crashGrider.ActivateCart();
        }
        _crashBrotherManager.StartMove();
    }
}

using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.InGame.LastFlight;
using WrightFliyer.OutoGame.Dialog;

public class LastFlightEventManager : MonoBehaviour
{
    [SerializeField] LastFlightBrotherMannager _brotherMannager;
    [SerializeField] LastFlightGriderController _lastFlightGriderController;
    [SerializeField] GasolineEngine _gasolineEngine;

    public LastFlightBrotherMannager BrotherMannager => _brotherMannager;
    public LastFlightGriderController LastFlightGriderController => _lastFlightGriderController;
    public GasolineEngine GasolineEngine => _gasolineEngine;

    public async UniTask StartLastFlightEvent()
    {
        await ExecuteBehave();

        if (Fade.instance == null)
        {
            Debug.LogWarning("[LastFlightEventManager] Fadeが見つかりません。", this);
            return;
        }

        await Fade.instance.FadeOutAsync(color: Color.white);
    }

    public async UniTask ExecuteBehave()
    {
        if (_brotherMannager == null)
        {
            Debug.LogWarning("[LastFlightEventManager] LastFlightBrotherMannagerがアサインされていません。", this);
            return;
        }

        if (_lastFlightGriderController != null)
        {
            _brotherMannager.SetGrider(_lastFlightGriderController.transform);
        }

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[LastFlightEventManager] DialogManagerが見つかりません。", this);
            return;
        }

        int count = DialogManager.instance.GetDialogStepCount();
        for (int i = 1; i <= count; i++)
        {
            var current = (DialogStep)i;
            await _brotherMannager.ChangeBehaviour(current);
            await DialogManager.instance.ShowDialog(current);
            await StartSpecificAction(i);
        }
    }

    public async UniTask StartSpecificAction(int step)
    {
        switch (step)
        {
            case 1:
                if (_gasolineEngine == null)
                {
                    Debug.LogWarning("[LastFlightEventManager] GasolineEngineがアサインされていません。", this);
                    return;
                }

                await _gasolineEngine.SetEngine();
                break;
            case 2:
                if (_lastFlightGriderController == null)
                {
                    Debug.LogWarning("[LastFlightEventManager] LastFlightGriderControllerがアサインされていません。", this);
                    return;
                }

                await _lastFlightGriderController.StartFlight();
                break;
            case 3:
                if (_brotherMannager != null)
                {
                    _brotherMannager.StopLookAtGrider();
                }

                break;
            default:
                await UniTask.CompletedTask;
                break;
        }
    }
}

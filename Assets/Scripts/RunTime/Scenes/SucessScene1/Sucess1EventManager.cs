using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class Sucess1EventManager : MonoBehaviour
{
    [SerializeField] AutoFlightPlane _autoFlightPlane;
    [SerializeField] FlightMonitor _flightMonitor;
    [SerializeField] SucessSceneBrotherController _brotherController;

    public async UniTask StartSucess1Event()
    {
        if (_autoFlightPlane == null)
        {
            Debug.LogWarning("[Sucess1EventManager] AutoFlightPlaneがアサインされていません。");
            return;
        }

        if (_flightMonitor == null)
        {
            Debug.LogWarning("[Sucess1EventManager] FlightMonitorがアサインされていません。");
            return;
        }

        _autoFlightPlane.Initialize();
        _flightMonitor.StartFly(_autoFlightPlane);
        if (_brotherController != null)
        {
            _brotherController.Initialize(() => _autoFlightPlane.transform.position);
            _brotherController.StartThink();
        }
        else
        {
            Debug.LogWarning("[Sucess1EventManager] SucessSceneBrotherControllerがアサインされていません。");
        }

        await UniTask.WaitUntil(_flightMonitor.IsTurnCountOverBorder, cancellationToken: destroyCancellationToken);
        _brotherController?.StartSolve();

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[Sucess1EventManager] DialogManagerが見つかりません。");
            return;
        }

        await DialogManager.instance.ShowDialog(DialogStep.Step1);

        if (SceneTransitioner.instance == null)
        {
            Debug.LogWarning("[Sucess1EventManager] SceneTransitionerが見つかりません。");
            return;
        }

        await SceneTransitioner.instance.TransitionAsync(SceneNames.SecondExperimentScene);
    }
}

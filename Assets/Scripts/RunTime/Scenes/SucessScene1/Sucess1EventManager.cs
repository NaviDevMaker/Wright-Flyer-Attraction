using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class Sucess1EventManager : MonoBehaviour
{
    [SerializeField] AutoFlightPlane _autoFlightPlane;
    [SerializeField] FlightMonitor _flightMonitor;
    [SerializeField] List<SucessSceneBrotherController> _brotherControllers;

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
        if (_brotherControllers == null || _brotherControllers.Count == 0)
        {
            Debug.LogWarning("[Sucess1EventManager] SucessSceneBrotherControllerがアサインされていません。");
        }
        else
        {
            for (int i = 0; i < _brotherControllers.Count; i++)
            {
                SucessSceneBrotherController brother = _brotherControllers[i];
                if (brother == null)
                {
                    continue;
                }

                brother.Initialize(() => _autoFlightPlane.transform.position);
                brother.StartThink();
            }
        }

        await UniTask.WaitUntil(_flightMonitor.IsTurnCountOverBorder, cancellationToken: destroyCancellationToken);
        StartSolve();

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

    void StartSolve()
    {
        if (_brotherControllers == null)
        {
            return;
        }

        for (int i = 0; i < _brotherControllers.Count; i++)
        {
            _brotherControllers[i]?.StartSolve();
        }
    }
}

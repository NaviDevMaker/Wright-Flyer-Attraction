using Cysharp.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEngine;

public abstract class BrotherMannager : MonoBehaviour
{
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

    protected virtual UniTask FirstBehaviour()
    {
        return UniTask.CompletedTask;
    }

    protected virtual UniTask SecondBehaviour()
    {
        return UniTask.CompletedTask;
    }

    protected virtual UniTask ThirdBehaviour()
    {
        return UniTask.CompletedTask;
    }

    protected virtual UniTask FouthBehaviour()
    {
        return UniTask.CompletedTask;
    }

    protected virtual UniTask LastBehaviour()
    {
        return UniTask.CompletedTask;
    }

    protected Transform FindPlayer()
    {
        XROrigin origin = XROriginProvider.instance != null ? XROriginProvider.instance.Origin : null;
        if (origin == null)
        {
            Debug.LogWarning($"[{GetType().Name}] プレイヤーが見つかりません。", this);
            return null;
        }

        if (origin.Camera != null)
        {
            return origin.Camera.transform;
        }

        return origin.transform;
    }
}

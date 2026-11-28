using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class FlyGriderState : StateBase<FirstFlyBrother>
{
    private CancellationTokenSource _cts;

    public FlyGriderState(FirstFlyBrother owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelRoutine();
        if (_owner.Animator != null)
        {
            _owner.Animator.Play(_owner._pullStateName);
        }
        else
        {
            Debug.LogWarning("[FlyGriderState] Animatorが見つかりません。");
        }

        if (_owner.GriderController != null)
        {
            _owner.GriderController.ActivateCart();
        }
        else
        {
            Debug.LogWarning("[FlyGriderState] GriderControllerが設定されていません。");
        }

        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        WaitAndContinueAsync(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelRoutine();
    }

    public override void OnUpdate()
    {
    }

    private async UniTaskVoid WaitAndContinueAsync(CancellationToken token)
    {
        float duration = Mathf.Max(_owner.Duration, 0f);
        if (duration > 0f)
        {
            await UniTask.Delay(System.TimeSpan.FromSeconds(duration), cancellationToken: token);
        }

        await DialogManager.instance.ShowDialog(DialogStep.Step2);
        token.ThrowIfCancellationRequested();

        if (SceneTransitioner.instance == null)
        {
            Debug.LogWarning("[FlyGriderState] SceneTransitionerが見つかりません。");
            return;
        }

        await SceneTransitioner.instance.TransitionAsync(SceneNames.FirstExperimentScene);
    }

    private void CancelRoutine()
    {
        if (_cts == null)
        {
            return;
        }

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }
}

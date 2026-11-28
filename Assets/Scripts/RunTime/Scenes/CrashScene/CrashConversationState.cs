using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

public class CrashConversationState : StateBase<CrashBrotherController>
{
    const float WaitSeconds = 1.5f;

    CancellationTokenSource _cts;

    public CrashConversationState(CrashBrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelRoutine();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        ConversationAsync(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelRoutine();
    }

    public override void OnUpdate()
    {
    }

    async UniTaskVoid ConversationAsync(CancellationToken token)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(WaitSeconds), cancellationToken: token);

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[CrashConversationState] DialogManagerが見つかりません。");
            return;
        }

        await DialogManager.instance.ShowDialog(DialogStep.Step2);
        token.ThrowIfCancellationRequested();

        if (SceneTransitioner.instance == null)
        {
            Debug.LogWarning("[CrashConversationState] SceneTransitionerが見つかりません。");
            return;
        }

        await SceneTransitioner.instance.TransitionAsync(SceneNames.FirstExperimentScene);
    }

    void CancelRoutine()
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

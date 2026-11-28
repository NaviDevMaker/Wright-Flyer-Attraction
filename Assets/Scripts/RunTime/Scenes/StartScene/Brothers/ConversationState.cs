using System.Threading;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame.Dialog;

public class ConversationState : StateBase<BrotherController>
{
    private static bool _isConversationRunning;
    private CancellationTokenSource _cts;

    public ConversationState(BrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelRoutine();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        RunConversationAsync(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelRoutine();
    }

    public override void OnUpdate()
    {
    }

    private async UniTaskVoid RunConversationAsync(CancellationToken token)
    {
        if (_isConversationRunning)
        {
            return;
        }

        _isConversationRunning = true;
        _owner.StopWalk();
        await DialogManager.instance.ShowDialog(DialogStep.Step1);
        token.ThrowIfCancellationRequested();
        await SceneTransitioner.instance.TransitionAsync(SceneNames.FirstFlyScene);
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

using System.Threading;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame.Dialog;

public class Step1State : StateBase<FirstFlyBrother>
{
    private CancellationTokenSource _cts;

    public Step1State(FirstFlyBrother owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelRoutine();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        ShowStep1Async(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelRoutine();
    }

    public override void OnUpdate()
    {
    }

    private async UniTaskVoid ShowStep1Async(CancellationToken token)
    {
        await DialogManager.instance. ShowDialog(DialogStep.Step1);
        token.ThrowIfCancellationRequested();
        _owner.ChangeState(_owner.FlyGriderState);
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

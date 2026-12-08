using System.Threading;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame.Dialog;

public class ConversationState : StateBase<BrotherController>
{
    private bool _isConversationRunning;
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
        PlayWalkSeAsync(token).Forget();
        await DialogManager.instance.ShowDialog(DialogStep.Step1);
        token.ThrowIfCancellationRequested();
        await SceneTransitioner.instance.TransitionAsync(SceneNames.FirstFlyScene);
    }

    async UniTaskVoid PlayWalkSeAsync(CancellationToken token)
    {
        int walkIndex = 0;
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySE(SEType.Walk, _owner.transform.position, out walkIndex);
                }

                await UniTask.Delay(System.TimeSpan.FromSeconds(0.3f), cancellationToken: token);

                if (AudioManager.instance != null)
                {
                    AudioManager.instance.StopSE(walkIndex, SEType.Walk);
                }
            }
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopSE(walkIndex, SEType.Walk);
            }
        }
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

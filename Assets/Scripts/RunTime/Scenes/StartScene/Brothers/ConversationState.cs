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
        Run(_cts.Token);
        ConversationAsync().Forget();
    }

    public override void OnExit()
    {
        CancelRoutine();
    }

    public override void OnUpdate()
    {
    }

    private async UniTaskVoid ConversationAsync()
    {
        if (_isConversationRunning)
        {
            return;
        }

        _isConversationRunning = true;
        await DialogManager.instance.ShowDialog(DialogStep.Step1);
        await SceneTransitioner.instance.TransitionAsync(SceneNames.FirstFlyScene);
    }

    void Run(CancellationToken token)
    {
        PlayWalkSeAsync(token).Forget();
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

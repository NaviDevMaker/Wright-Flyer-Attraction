using Cysharp.Threading.Tasks;
using UnityEngine;

public class StartTrigger : EventTriggerBase
{
    void Start()
    {
        InvokeWhenReadyAsync().Forget();
    }

    async UniTaskVoid InvokeWhenReadyAsync()
    {
        await UniTask.WaitUntil(() => _targetEvent != null, cancellationToken: destroyCancellationToken);
        InvokeEvent();
    }
}

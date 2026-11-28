using Cysharp.Threading.Tasks;
using UnityEngine;

public class Sucess1Event : EventBase
{
    [SerializeField] Sucess1EventManager _sucess1EventManager;

    protected override void StartEvent()
    {
        if (_isStartedEvent)
        {
            return;
        }

        base.StartEvent();
        if (ActionManager.instance != null)
        {
            ActionManager.instance.LockMovement();
        }
        else
        {
            Debug.LogWarning("[Sucess1Event] ActionManagerが見つかりません。");
        }

        if (_sucess1EventManager == null)
        {
            Debug.LogWarning("[Sucess1Event] Sucess1EventManagerが見つかりません。");
            return;
        }

        _sucess1EventManager.StartSucess1Event().Forget();
    }
}

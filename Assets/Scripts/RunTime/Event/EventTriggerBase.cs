using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
public class EventTriggerBase:MonoBehaviour
{
    public Vector3 Position => transform.position;

    protected UnityAction _targetEvent;
    public virtual void Initialize(UnityEngine.Events.UnityAction customEvent)
    {
        _targetEvent = customEvent;
    }

    protected virtual void InvokeEvent()
    {
        _targetEvent.Invoke();
    }

}

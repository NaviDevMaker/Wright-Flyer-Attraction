using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.Events;
public  class EventBase:MonoBehaviour
{
    [SerializeField] private EventData _triggerData;

    protected bool _isStartedEvent = false;
    private bool _hasStartedTriggerAction;

    public virtual void Initialize(EventTriggerBase trigger)
    {
        StartTriggerAction(trigger);
    }
    void StartTriggerAction(EventTriggerBase trigger)
    {
        if (_hasStartedTriggerAction || _triggerData == null || trigger == null)
            return;

        switch (_triggerData.TriggerType)
        {
            case TriggerType.Distance:
                if (_triggerData is DistanceEventData distanceData)
                {
                    _hasStartedTriggerAction = true;
                    var floatInfomation = new TriggerActions.FloatInfomation(
                        trigger.Position,
                        distanceData._amplitude,
                        distanceData._speed);
                    TriggerActions.FloatUntilTriggered(floatInfomation, distanceData.targetObj, () => _isStartedEvent, destroyCancellationToken).Forget();
                }
                break;
            case TriggerType.Start:
                break;
        }
    }
    protected virtual void StartEvent()
    {
        _isStartedEvent = true;
    }

    public UnityAction GetEvent()
    {
        return StartEvent;
    }
}

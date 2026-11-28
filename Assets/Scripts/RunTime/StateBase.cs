using UnityEngine;

public abstract class StateBase<TOwner> where TOwner : MonoBehaviour
{
    public StateBase(TOwner owner){ _owner = owner; }
    protected TOwner _owner;
    public abstract void OnEnter();
    public abstract void OnUpdate();
    public abstract void OnExit();
}

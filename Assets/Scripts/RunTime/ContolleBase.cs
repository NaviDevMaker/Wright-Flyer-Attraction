using UnityEngine;

public abstract class ContolleBase<TPlayer> : MonoBehaviour where TPlayer : ContolleBase<TPlayer>
{
    protected Animator _animator;

    public StateBase<TPlayer> _currentState { get; private set; }
    public Animator Animator => _animator;

    protected virtual void Awake()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            Debug.LogWarning($"[{typeof(TPlayer).Name}] Animatorが見つかりません。", this);
        }
    }

    protected virtual void Update()
    {
        _currentState?.OnUpdate();
    }

    public void ChangeState(StateBase<TPlayer> nextState)
    {
        _currentState?.OnExit();
        _currentState = nextState;
        string stateName = _currentState == null ? "null" : _currentState.GetType().Name;
        Debug.Log($"[{typeof(TPlayer).Name}] currentState: {stateName}", this);
        _currentState?.OnEnter();
    }
}

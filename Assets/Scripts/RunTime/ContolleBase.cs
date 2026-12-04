using UnityEngine;

public abstract class ContolleBase<TPlayer> : MonoBehaviour where TPlayer : ContolleBase<TPlayer>
{
    protected Animator _animator;

    public StateBase<TPlayer> _currentState { get; private set; }
    public Animator Animator => _animator;

    protected virtual void Awake()
    {
        _animator = ResolveAnimator();
        if (_animator == null)
        {
            Debug.LogWarning($"[{typeof(TPlayer).Name}] Animatorが見つかりません。", this);
            return;
        }

        // 移動はスクリプト側で行う。クリップの Root Motion で座標を上書きしない。
        _animator.applyRootMotion = false;
    }

    Animator ResolveAnimator()
    {
        Animator[] animators = GetComponentsInChildren<Animator>(true);
        Animator chosen = null;
        for (int i = 0; i < animators.Length; i++)
        {
            animators[i].applyRootMotion = false;
            if (animators[i].runtimeAnimatorController != null)
                chosen = animators[i];
        }

        if (chosen == null)
        {
            chosen = GetComponent<Animator>();
            if (chosen == null && animators.Length > 0)
                chosen = animators[0];
            return chosen;
        }

        // FBX に最初から付いている Animator はコントローラーを持たない。
        // 同じオブジェクトで両方動くと姿勢が打ち消し合うので、そちらは止める。
        for (int i = 0; i < animators.Length; i++)
        {
            Animator other = animators[i];
            if (other == chosen || other.runtimeAnimatorController != null)
                continue;
            if (other.gameObject == chosen.gameObject)
                other.enabled = false;
        }

        return chosen;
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

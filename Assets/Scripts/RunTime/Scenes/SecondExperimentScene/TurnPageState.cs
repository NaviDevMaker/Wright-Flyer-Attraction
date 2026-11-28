using UnityEngine;

public class TurnPageState : StateBase<WilburContorller>
{
    float _elapsed;
    float _duration;
    bool _finished;

    public TurnPageState(WilburContorller owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        _finished = false;
        _elapsed = 0f;
        _duration = Mathf.Max(_owner.Duration, 0f);
        SetTurningPage(true);
    }

    public override void OnUpdate()
    {
        if (_finished)
        {
            return;
        }

        _elapsed += Time.deltaTime;
        if (_elapsed < _duration)
        {
            return;
        }

        _finished = true;
        _owner.CompleteMove();
    }

    public override void OnExit()
    {
        SetTurningPage(false);
    }

    void SetTurningPage(bool isTurningPage)
    {
        if (_owner.Animator == null)
        {
            return;
        }

        _owner.Animator.SetBool("isTurningPage", isTurningPage);
    }
}

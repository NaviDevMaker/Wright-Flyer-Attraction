using UnityEngine;

public class WriteState : StateBase<OliverController>
{
    float _elapsed;
    float _duration;
    bool _finished;

    public WriteState(OliverController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        _finished = false;
        _elapsed = 0f;
        _duration = Mathf.Max(_owner.Duration, 0f);
        SetWriting(true);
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
        SetWriting(false);
    }

    void SetWriting(bool isWriting)
    {
        if (_owner.Animator == null)
        {
            return;
        }

        _owner.Animator.SetBool("isWriting", isWriting);
    }
}

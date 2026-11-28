using UnityEngine;

public class ThinkWalkState<TPlayer> : StateBase<TPlayer> where TPlayer : SecondBrother<TPlayer>
{
    Vector3 _startPosition;
    Quaternion _startRotation;
    Vector3 _outTarget;
    float _elapsed;
    float _duration;
    bool _finished;

    public ThinkWalkState(TPlayer owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        _finished = false;
        _elapsed = 0f;
        _duration = Mathf.Max(_owner.Duration, 0f);
        _startPosition = _owner.transform.position;
        _startRotation = _owner.transform.rotation;
        _outTarget = _startPosition + GetRandomSide() * _owner.MoveAmount;
        SetWalking(true);
    }

    public override void OnUpdate()
    {
        if (_finished)
        {
            return;
        }

        if (_duration <= 0f)
        {
            Finish();
            return;
        }

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);
        Apply(t);
        if (t >= 1f)
        {
            Finish();
        }
    }

    public override void OnExit()
    {
        SetWalking(false);
    }

    Vector3 GetRandomSide()
    {
        Vector3 right = _owner.transform.right;
        right.y = 0f;
        if (right.sqrMagnitude <= 0.0001f)
        {
            right = Vector3.right;
        }

        right.Normalize();
        return Random.value < 0.5f ? -right : right;
    }

    void Apply(float t)
    {
        Vector3 position;
        Vector3 face;
        if (t <= 0.5f)
        {
            float u = t / 0.5f;
            position = Vector3.Lerp(_startPosition, _outTarget, u);
            face = _outTarget - _startPosition;
        }
        else
        {
            float u = (t - 0.5f) / 0.5f;
            position = Vector3.Lerp(_outTarget, _startPosition, u);
            face = _startPosition - _outTarget;
        }

        position.y = _startPosition.y;
        _owner.transform.position = position;
        face.y = 0f;
        if (face.sqrMagnitude > 0.0001f)
        {
            _owner.transform.rotation = Quaternion.LookRotation(face);
        }
    }

    void Finish()
    {
        _finished = true;
        _owner.transform.position = _startPosition;
        _owner.transform.rotation = _startRotation;
        _owner.CompleteMove();
    }

    void SetWalking(bool isWalking)
    {
        if (_owner.Animator == null)
        {
            return;
        }

        _owner.Animator.SetBool("IsWalking", isWalking);
    }
}

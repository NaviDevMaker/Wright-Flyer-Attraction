using UnityEngine;

public class BrotherController : ContolleBase<BrotherController>
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _arriveDistance = 1.5f;
    [SerializeField] private float _moveSpeed = 1.5f;
    [SerializeField] private float _rotateDuration = 0.5f;
    [field:SerializeField] public float _targetOffset = 1.5f;
    [SerializeField] private float _walkDuration = 2f;
    [SerializeField] private string _walkParameter = "IsWalking";

    private WalkState _walkState;
    private MoveToPlayerState _moveToPlayerState;
    private ConversationState _conversationState;

    public WalkState WalkState => _walkState;
    public ConversationState ConversationState => _conversationState;
    public Transform Target
    {
        get
        {
            if (_target != null)
            {
                return _target;
            }

            var origin = XROriginProvider.instance != null ? XROriginProvider.instance.Origin : null;
            if (origin != null && origin.Camera != null)
            {
                return origin.Camera.transform;
            }

            return null;
        }
    }


    public float ArriveDistance => _arriveDistance;
    public float MoveSpeed => _moveSpeed;
    public float RotateDuration => _rotateDuration;
    public float WalkDuration => _walkDuration;

    private void Awake()
    {
        base.Awake();
        _walkState = new WalkState(this);
        _moveToPlayerState = new MoveToPlayerState(this);
        _conversationState = new ConversationState(this);
    }

    public void StartMove()
    {
        ChangeState(_moveToPlayerState);
    }

    public void PlayWalk()
    {
        if (_animator == null)
        {
            return;
        }

        _animator.speed = 1f;
        _animator.SetBool(_walkParameter, true);
    }

    public void StopWalk()
    {
        if (_animator == null)
        {
            return;
        }

        _animator.SetBool(_walkParameter, false);
    }
}

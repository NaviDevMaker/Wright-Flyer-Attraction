using System;
using Unity.XR.CoreUtils;
using UnityEngine;

public class CrashBrotherController : ContolleBase<CrashBrotherController>
{
    public Func<float> CurrentGriderPos { get; private set; }
    [SerializeField] private float _moveSpeed = 1.5f;
    [SerializeField] private float _escapeNormalizedPos = 0.5f;
    [SerializeField] private float _playerFrontOffset = 1.5f;

    IdleState _idleState;
    EscapeState _escapeState;
    CrashConversationState _crashConversationState;
    Transform _player;

    public float MoveSpeed => _moveSpeed;
    public float EscapeNormalizedPos => _escapeNormalizedPos;
    public Transform Player => _player;
    public float PlayerFrontOffset => _playerFrontOffset;
    public IdleState IdleState => _idleState;
    public EscapeState EscapeState => _escapeState;
    public CrashConversationState CrashConversationState => _crashConversationState;

    protected override void Awake()
    {
        base.Awake();
        XROrigin origin = XROriginProvider.instance.Origin;
        _player = origin != null ? origin.transform : null;
        if (_player == null)
        {
            Debug.LogWarning("[CrashBrotherController] Playerが見つかりません。", this);
        }

        _idleState = new IdleState(this);
        _escapeState = new EscapeState(this);
        _crashConversationState = new CrashConversationState(this);
    }

    public void Initialize(Func<float> currentGriderPos)
    {
        CurrentGriderPos = currentGriderPos;
    }

    public void SetEscape(bool isEscaping)
    {
        if (_animator == null)
        {
            return;
        }

        _animator.SetBool("Escape", isEscaping);
    }

    public void StartMove()
    {
        ChangeState(_idleState);
    }
}

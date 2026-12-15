using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EscapeState : StateBase<CrashBrotherController>
{
    const float GroundRayOriginHeight = 2f;
    const float GroundRayDistance = 10f;
    const float ArriveDistance = 0.05f;
    const int RaiseHandFrame = 40;

    CancellationTokenSource _cts;

    public EscapeState(CrashBrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelMove();
        _owner.SetEscape(true);
        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        EscapeAsync(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelMove();
        _owner.SetEscape(false);
    }

    public override void OnUpdate()
    {
    }

    async UniTaskVoid EscapeAsync(CancellationToken token)
    {
        await WaitRaiseHandAsync(token);
        token.ThrowIfCancellationRequested();
        await MoveToPlayerFront(token);
        token.ThrowIfCancellationRequested();
        _owner.ChangeState(_owner.CrashConversationState);
    }

    async UniTask WaitRaiseHandAsync(CancellationToken token)
    {
        Animator animator = _owner.Animator;
        if (animator == null)
        {
            Debug.LogWarning("[EscapeState] Animatorが見つかりません。");
            return;
        }

        float raiseNormalizedTime = 0f;
        bool hasRaiseTime = false;
        while (!token.IsCancellationRequested)
        {
            if (!animator.IsInTransition(0))
            {
                AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
                if (info.IsName("Escape"))
                {
                    if (!hasRaiseTime)
                    {
                        raiseNormalizedTime = ResolveRaiseHandNormalizedTime(animator);
                        hasRaiseTime = true;
                    }

                    if (info.normalizedTime >= raiseNormalizedTime)
                    {
                        return;
                    }
                }
            }

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }

    static float ResolveRaiseHandNormalizedTime(Animator animator)
    {
        AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
        if (clips.Length > 0 && clips[0].clip != null)
        {
            AnimationClip clip = clips[0].clip;
            if (clip.length > 0f && clip.frameRate > 0f)
            {
                return (RaiseHandFrame / clip.frameRate) / clip.length;
            }
        }

        return RaiseHandFrame / 119f;
    }

    async UniTask MoveToPlayerFront(CancellationToken token)
    {
        Transform player = _owner.Player;
        if (player == null)
        {
            Debug.LogWarning("[EscapeState] プレイヤーが設定されていません。");
            return;
        }

        Transform ownerTransform = _owner.transform;
        PlayWalkSeAsync(token).Forget();
        while (true)
        {
            token.ThrowIfCancellationRequested();
            Vector3 destination = GetDestination(ownerTransform.position, player);
            Vector3 toDestination = destination - ownerTransform.position;
            toDestination.y = 0f;
            if (toDestination.sqrMagnitude <= ArriveDistance * ArriveDistance)
            {
                SetPositionOnGround(ownerTransform, destination);
                LookAtHorizontal(ownerTransform, destination);
                return;
            }

            Vector3 next = Vector3.MoveTowards(
                ownerTransform.position,
                destination,
                _owner.MoveSpeed * Time.deltaTime);
            SetPositionOnGround(ownerTransform, next);
            LookAtHorizontal(ownerTransform, destination);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }

    async UniTaskVoid PlayWalkSeAsync(CancellationToken token)
    {
        int walkIndex = 0;
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySE(SEType.Walk, _owner.transform.position, out walkIndex);
                }

                await UniTask.Delay(System.TimeSpan.FromSeconds(0.3f), cancellationToken: token);

                if (AudioManager.instance != null)
                {
                    AudioManager.instance.StopSE(walkIndex, SEType.Walk);
                }
            }
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopSE(walkIndex, SEType.Walk);
            }
        }
    }

    Vector3 GetDestination(Vector3 start, Transform player)
    {
        Vector3 front = player.forward;
        front.y = 0f;
        if (front.sqrMagnitude <= 0.0001f)
        {
            front = player.position - start;
            front.y = 0f;
        }

        if (front.sqrMagnitude <= 0.0001f)
        {
            return start;
        }

        Vector3 destination = player.position + front.normalized * _owner.PlayerFrontOffset;
        destination.y = start.y;
        return destination;
    }

    static void SetPositionOnGround(Transform ownerTransform, Vector3 position)
    {
        Vector3 origin = position + Vector3.up * GroundRayOriginHeight;
        //if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundRayDistance, LayerUtiliys.GetMask.Ground))
        //{
        //    position.y = hit.point.y;
        //}

        ownerTransform.position = position;
    }

    static void LookAtHorizontal(Transform ownerTransform, Vector3 destination)
    {
        Vector3 look = destination - ownerTransform.position;
        look.y = 0f;
        if (look.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        ownerTransform.rotation = Quaternion.LookRotation(look);
    }

    void CancelMove()
    {
        if (_cts == null)
        {
            return;
        }

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }
}

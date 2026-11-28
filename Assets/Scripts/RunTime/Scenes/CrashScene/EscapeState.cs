using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EscapeState : StateBase<CrashBrotherController>
{
    const float GroundRayOriginHeight = 2f;
    const float GroundRayDistance = 10f;
    const float ArriveDistance = 0.05f;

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
        await MoveToPlayerFront(token);
        token.ThrowIfCancellationRequested();
        _owner.ChangeState(_owner.CrashConversationState);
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
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundRayDistance, LayerUtiliys.GetMask.Ground))
        {
            position.y = hit.point.y;
        }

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

using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MoveToPlayerState : StateBase<BrotherController>
{
    private const float GroundRayOriginHeight = 2f;
    private const float GroundRayDistance = 10f;

    private CancellationTokenSource _cts;

    public MoveToPlayerState(BrotherController owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        CancelWait();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(_owner.destroyCancellationToken);
        WaitAndChangeAsync(_cts.Token).Forget();
    }

    public override void OnExit()
    {
        CancelWait();
    }

    public override void OnUpdate()
    {
    }

    private async UniTaskVoid WaitAndChangeAsync(CancellationToken token)
    {
        _owner.PlayWalk();
        PlayWalkSeAsync(token).Forget();
        await MoveToPlayer(token);
        await RotateToPlayerFoward(token);
        _owner.ChangeState(_owner.ConversationState);
    }

    private async UniTask MoveToPlayer(CancellationToken token)
    {
        Transform ownerTransform = _owner.transform;
        Transform target = _owner.Target;
        //float offset = _owner._targetOffset;
        if (target == null)
        {
            Debug.LogWarning("[MoveToPlayerState] Targetが設定されていません。");
            return;
        }

        Vector3 start = ownerTransform.position;
        Vector3 destination = GetDestination(start, target.position );
        float duration = Mathf.Max(_owner.WalkDuration, 0f);

        if (duration <= 0f)
        {
            SetPositionOnGround(ownerTransform, destination);
            LookAtHorizontal(ownerTransform, destination);
            return;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 nextPosition = Vector3.Lerp(start, destination, t);
            SetPositionOnGround(ownerTransform, nextPosition);
            LookAtHorizontal(ownerTransform, destination);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        SetPositionOnGround(ownerTransform, destination);
        LookAtHorizontal(ownerTransform, destination);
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

    async UniTask RotateToPlayerFoward(CancellationToken token)
    {
        var duration = _owner.RotateDuration;
        var start = _owner.transform.rotation;
        var targetRot = Quaternion.LookRotation(_owner.Target.forward);
        var elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            var t01 = Mathf.Clamp01(elapsed / duration);
            var current = Quaternion.Lerp(start, targetRot, t01);
            _owner.transform.rotation = current;
            await UniTask.Yield(cancellationToken:token);
        }
    }

    private Vector3 GetDestination(Vector3 start, Vector3 targetPosition)
    {
        float zDelta = targetPosition.z - start.z;
        if (Mathf.Abs(zDelta) <= _owner.ArriveDistance)
        {
            return start;
        }

        Vector3 destination = start;
        destination.z = targetPosition.z + _owner.Target.forward.z * _owner.ArriveDistance;
        return destination;
    }

    private static void SetPositionOnGround(Transform ownerTransform, Vector3 position)
    {
        Vector3 origin = position + Vector3.up * GroundRayOriginHeight;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundRayDistance, LayerUtiliys.GetMask.Ground))
        {
            position.y = hit.point.y;
        }

        ownerTransform.position = position;
    }

    private static void LookAtHorizontal(Transform ownerTransform, Vector3 destination)
    {
        Vector3 look = destination - ownerTransform.position;
        look.y = 0f;
        if (look.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        ownerTransform.rotation = Quaternion.LookRotation(look);
    }

    private void CancelWait()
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

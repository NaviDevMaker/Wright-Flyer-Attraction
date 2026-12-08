using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ControllerMotion
{
    const float GroundRayOriginHeight = 2f;
    const float GroundRayDistance = 10f;

    public static void Play(Animator animator, string stateName)
    {
        if (animator == null)
        {
            Debug.LogWarning("[ControllerMotion] Animatorがありません。");
            return;
        }

        if (string.IsNullOrEmpty(stateName))
        {
            Debug.LogWarning("[ControllerMotion] アニメーション名が空です。");
            return;
        }

        animator.Play(stateName, 0, 0f);
    }

    public static async UniTask PlayAndWaitAsync(Animator animator, string stateName, CancellationToken token)
    {
        Play(animator, stateName);
        if (animator == null || string.IsNullOrEmpty(stateName))
        {
            return;
        }

        await UniTask.Yield(PlayerLoopTiming.Update, token);

        bool seen = false;
        while (!token.IsCancellationRequested)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            bool isTarget = info.IsName(stateName);
            bool inTransition = animator.IsInTransition(0);
            if (!inTransition && isTarget)
            {
                seen = true;
                if (info.normalizedTime >= 1f)
                {
                    return;
                }
            }

            if (seen && !inTransition && !isTarget)
            {
                return;
            }

            if (!seen && !inTransition && !isTarget)
            {
                Debug.LogWarning($"[ControllerMotion] {stateName} が再生されていません。");
                return;
            }

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }

    public static async UniTask WalkFacingAsync(
        Transform self,
        Animator animator,
        string walkParameter,
        Transform player,
        float moveSpeed,
        float stopDistance,
        CancellationToken token)
    {
        if (self == null || player == null)
        {
            Debug.LogWarning("[ControllerMotion] 移動元かプレイヤーがありません。");
            return;
        }

        Vector3 side = Flat(self.position) - Flat(player.position);
        if (side.sqrMagnitude <= 0.0001f)
        {
            side = Vector3.back;
        }

        side.Normalize();
        float keepDistance = Mathf.Max(stopDistance, 0f);
        SetWalking(animator, walkParameter, true);
        CancellationTokenSource seCts = CancellationTokenSource.CreateLinkedTokenSource(token);
        PlayWalkSeAsync(self, seCts.Token).Forget();
        try
        {
            while (!token.IsCancellationRequested)
            {
                Vector3 stopPoint = Flat(player.position) + side * keepDistance;
                stopPoint.y = self.position.y;
                Vector3 toStop = stopPoint - self.position;
                toStop.y = 0f;
                float remaining = toStop.magnitude;
                FaceHorizontal(self, stopPoint);
                if (remaining <= 0.01f || moveSpeed <= 0f)
                {
                    PlaceOnGround(self, stopPoint);
                    break;
                }

                float travel = Mathf.Min(moveSpeed * Time.deltaTime, remaining);
                Vector3 next = self.position + toStop / remaining * travel;
                next.y = self.position.y;
                PlaceOnGround(self, next);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        finally
        {
            seCts.Cancel();
            seCts.Dispose();
        }

        FaceHorizontal(self, player.position);
        SetWalking(animator, walkParameter, false);
    }

    static async UniTaskVoid PlayWalkSeAsync(Transform self, CancellationToken token)
    {
        int walkIndex = 0;
        try
        {
            while (!token.IsCancellationRequested && self != null)
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySE(SEType.Walk, self.position, out walkIndex);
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

    static Vector3 Flat(Vector3 position)
    {
        position.y = 0f;
        return position;
    }

    public static void SetWalking(Animator animator, string walkParameter, bool isWalking)
    {
        if (animator == null || string.IsNullOrEmpty(walkParameter))
        {
            return;
        }

        animator.SetBool(walkParameter, isWalking);
    }

    static void FaceHorizontal(Transform self, Vector3 worldPosition)
    {
        Vector3 direction = worldPosition - self.position;
        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        self.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    static void PlaceOnGround(Transform self, Vector3 position)
    {
        Vector3 origin = position + Vector3.up * GroundRayOriginHeight;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundRayDistance, LayerUtiliys.GetMask.Ground))
        {
            position.y = hit.point.y;
        }

        self.position = position;
    }
}

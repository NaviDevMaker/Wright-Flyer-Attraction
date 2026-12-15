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

    public static void PlayWithSe(Animator animator, Transform source, string stateName, SEType seType, CancellationToken token)
    {
        Play(animator, stateName);
        PlayStateSe(animator, source, stateName, seType, token);
    }

    public static void PlayStateSe(Animator animator, Transform source, string stateName, SEType seType, CancellationToken token)
    {
        FollowStateSeAsync(animator, source, stateName, seType, token).Forget();
    }

    public static async UniTask PlayAndWaitWithSeAsync(Animator animator, Transform source, string stateName, SEType seType, CancellationToken token)
    {
        Play(animator, stateName);
        int index = 0;
        try
        {
            PlaySe(source, seType, out index);
            await WaitClipAsync(animator, stateName, token);
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
            StopSe(index, seType);
        }
    }

    public static async UniTask PlayAndWaitAsync(Animator animator, string stateName, CancellationToken token)
    {
        Play(animator, stateName);
        await WaitForStateEndAsync(animator, stateName, token);
    }

    static async UniTask WaitForStateEndAsync(Animator animator, string stateName, CancellationToken token)
    {
        if (animator == null || string.IsNullOrEmpty(stateName))
        {
            return;
        }

        bool seen = false;
        int missedFrames = 0;
        float startNormalized = -1f;
        const int MissLimit = 30;

        while (!token.IsCancellationRequested)
        {
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, token);

            bool inTransition = animator.IsInTransition(0);
            AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(0);
            bool isCurrent = current.IsName(stateName);
            bool isNext = inTransition && animator.GetNextAnimatorStateInfo(0).IsName(stateName);
            if (isCurrent || isNext)
            {
                seen = true;
                missedFrames = 0;
            }

            if (!inTransition && isCurrent && !IsLoopState(animator, stateName))
            {
                if (startNormalized < 0f)
                {
                    startNormalized = current.normalizedTime;
                }

                float cycleEnd = Mathf.Floor(startNormalized) + 1f;
                if (cycleEnd > startNormalized && current.normalizedTime >= cycleEnd)
                {
                    return;
                }
            }
            else if (!inTransition && !isCurrent)
            {
                if (seen)
                {
                    return;
                }

                missedFrames++;
                if (missedFrames >= MissLimit)
                {
                    Debug.LogWarning($"[ControllerMotion] {stateName} が再生されていません。");
                    return;
                }
            }
        }
    }

    static async UniTaskVoid FollowStateSeAsync(Animator animator, Transform source, string stateName, SEType seType, CancellationToken token)
    {
        int index = 0;
        try
        {
            Debug.Log($"呼びます");
            await UniTask.Yield(cancellationToken: token);
            PlaySe(source, seType, out index);
            await WaitClipAsync(animator, stateName, token);
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
             Debug.Log($"止めます");
            StopSe(index, seType);
        }
    }

    static async UniTask WaitClipAsync(Animator animator, string stateName, CancellationToken token)
    {
        if (IsLoopState(animator, stateName))
        {
            await WaitForStateEndAsync(animator, stateName, token);
            return;
        }

        float length = ClipLength(animator, stateName);
        float speed = animator != null && animator.speed > 0.01f ? animator.speed : 1f;
        if (length > 0f)
        {
            await UniTask.Delay(System.TimeSpan.FromSeconds(length / speed), cancellationToken: token);
            return;
        }

        await WaitForStateEndAsync(animator, stateName, token);
    }

    static bool IsLoopState(Animator animator, string stateName)
    {
        AnimationClip clip = FindClip(animator, stateName);
        return clip != null && clip.isLooping;
    }

    static float ClipLength(Animator animator, string stateName)
    {
        if (animator == null || animator.runtimeAnimatorController == null || string.IsNullOrEmpty(stateName))
        {
            return 0f;
        }

        AnimationClip clip = FindClip(animator, stateName);
        return clip != null ? clip.length : 0f;
    }

    static AnimationClip FindClip(Animator animator, string stateName)
    {
        if (animator == null || animator.runtimeAnimatorController == null || string.IsNullOrEmpty(stateName))
        {
            return null;
        }

        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
        AnimationClip fallback = null;
        string collapsedState = CollapseDoubles(stateName);
        for (int i = 0; i < clips.Length; i++)
        {
            AnimationClip clip = clips[i];
            if (clip == null)
            {
                continue;
            }

            if (clip.name == stateName)
            {
                return clip;
            }

            if (fallback == null && CollapseDoubles(clip.name) == collapsedState)
            {
                fallback = clip;
            }
        }

        return fallback;
    }

    static string CollapseDoubles(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        var collapsed = new System.Text.StringBuilder(value.Length);
        for (int i = 0; i < value.Length; i++)
        {
            if (i == 0 || value[i] != value[i - 1])
            {
                collapsed.Append(value[i]);
            }
        }

        return collapsed.ToString();
    }

    static void PlaySe(Transform source, SEType seType, out int index)
    {
        index = 0;
        if (AudioManager.instance == null || source == null)
        {
            return;
        };

        AudioManager.instance.PlaySE(seType, source.position, out index);
    }

    static void StopSe(int index, SEType seType)
    {
        if (AudioManager.instance == null)
        {
            return;
        }

        AudioManager.instance.StopSE(index, seType);
    }

    public static async UniTask WalkFacingAsync(
        Transform self,
        Animator animator,
        string walkParameter,
        Transform player,
        float moveSpeed,
        float stopDistance,
        CancellationToken token,
        bool isRealGround = true)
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
                    PlaceOnGround(self, stopPoint, isRealGround);
                    break;
                }

                float travel = Mathf.Min(moveSpeed * Time.deltaTime, remaining);
                Vector3 next = self.position + toStop / remaining * travel;
                next.y = self.position.y;
                PlaceOnGround(self, next, isRealGround);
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

    static void PlaceOnGround(Transform self, Vector3 position,bool isRealGround)
    {
        Vector3 origin = position + Vector3.up * GroundRayOriginHeight;
        if (isRealGround)
        {
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundRayDistance, LayerUtiliys.GetMask.Ground))
            {
                position.y = hit.point.y;
            }
        }     
        else position.y = self.position.y;
        self.position = position;
    }
}

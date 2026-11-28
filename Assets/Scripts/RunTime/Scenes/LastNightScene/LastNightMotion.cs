using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WrightFliyer.InGame.LastNight
{
    public static class LastNightMotion
    {
        const float GroundRayOriginHeight = 2f;
        const float GroundRayDistance = 10f;

        public static void Play(Animator animator, string stateName)
        {
            if (animator == null)
            {
                Debug.LogWarning("[LastNightMotion] Animatorがありません。");
                return;
            }

            if (string.IsNullOrEmpty(stateName))
            {
                Debug.LogWarning("[LastNightMotion] アニメーション名が空です。");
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

            while (!token.IsCancellationRequested)
            {
                AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
                bool isTarget = info.IsName(stateName);
                if (!animator.IsInTransition(0) && isTarget && info.normalizedTime >= 1f)
                {
                    return;
                }

                if (!animator.IsInTransition(0) && !isTarget)
                {
                    Debug.LogWarning($"[LastNightMotion] {stateName} が再生されていません。");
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
                Debug.LogWarning("[LastNightMotion] 移動元かプレイヤーがありません。");
                return;
            }

            SetWalking(animator, walkParameter, true);
            while (!token.IsCancellationRequested)
            {
                Vector3 toPlayer = player.position - self.position;
                toPlayer.y = 0f;
                float distance = toPlayer.magnitude;
                FaceHorizontal(self, player.position);
                if (distance <= stopDistance || moveSpeed <= 0f)
                {
                    break;
                }

                float travel = Mathf.Min(moveSpeed * Time.deltaTime, distance - stopDistance);
                Vector3 next = self.position + toPlayer.normalized * travel;
                PlaceOnGround(self, next);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            FaceHorizontal(self, player.position);
            SetWalking(animator, walkParameter, false);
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
}

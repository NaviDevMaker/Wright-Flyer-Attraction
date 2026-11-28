using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public static class TriggerActions
{
   
    public static async UniTaskVoid FloatUntilTriggered(FloatInfomation floatInfomation,GameObject target, Func<bool> isTriggered, CancellationToken token)
    {
        if (target == null || isTriggered == null)
            return;
        var originPos = floatInfomation._originPos;
        var obj = UnityEngine.Object.Instantiate(target, originPos, Quaternion.identity);
        Transform targetTransform = obj.transform;
        float elapsed = 0f;
        var speed = floatInfomation._speed;
        var aplitude = floatInfomation._amplitude;
        try
        {
            while (!isTriggered())
            {
                token.ThrowIfCancellationRequested();
                if (target == null)
                    return;

                elapsed += Time.deltaTime;
                Vector3 next = originPos;
                next.y += Mathf.Sin(elapsed * speed) * aplitude;
                targetTransform.position = next;
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        finally
        {
            if (target != null)
                targetTransform.position = originPos;
        }

       
    }
    public struct FloatInfomation
    {
        public Vector3 _originPos { get; private set; }
        public float _amplitude { get; private set; }
        public float _speed { get; private set; }
        public FloatInfomation(Vector3 originPos, float amplitude, float speed)
        {
            this._originPos = originPos;
            this._amplitude = amplitude;
            this._speed = speed;
        }
    }
}

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[Serializable]
public class RaisedPart
{
    const float ArriveDistance = 0.01f;

    [SerializeField] GriderBehaviour _appearance = new();
    [SerializeField, Min(0f)] float _raiseAmount = 1f;
    [SerializeField, Min(0f)] float _returnSpeed = 0.4f;

    Vector3 _initialPosition;

    public void HideRaised(GameObject target, GameObject owner)
    {
        if (target == null)
        {
            Debug.LogWarning("[RaisedPart] targetがありません。");
            return;
        }

        _initialPosition = target.transform.position;
        Vector3 raised = _initialPosition;
        raised.y += _raiseAmount;
        target.transform.position = raised;
        _appearance.Hide(target, owner);
    }

    public UniTask AppearAsync(GameObject target, GameObject owner, CancellationToken token)
    {
        return _appearance.AppearAsync(target, owner, token);
    }

    public async UniTask MoveToInitialYAsync(Transform target, Func<bool> canMove, CancellationToken token)
    {
        if (target == null)
        {
            Debug.LogWarning("[RaisedPart] 移動する対象がありません。");
            return;
        }

        while (Mathf.Abs(target.position.y - _initialPosition.y) > ArriveDistance)
        {
            token.ThrowIfCancellationRequested();
            if (canMove == null || canMove())
            {
                Vector3 position = target.position;
                position.y = Mathf.MoveTowards(position.y, _initialPosition.y, _returnSpeed * Time.deltaTime);
                target.position = position;
            }

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        Vector3 settled = target.position;
        settled.y = _initialPosition.y;
        target.position = settled;
    }
}

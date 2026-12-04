using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PointSelection
{
    Collider[] _colliders;
    bool _waitingSelect;
    UniTaskCompletionSource _selected;

    public void Bind(GameObject owner)
    {
        _colliders = owner.GetComponents<Collider>();
    }

    public void SetReactive(MonoBehaviour behaviour, bool isReactive)
    {
        behaviour.enabled = isReactive;
        if (_colliders == null)
        {
            return;
        }

        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null)
            {
                _colliders[i].enabled = isReactive;
            }
        }
    }

    public void OnSelected()
    {
        if (!_waitingSelect)
        {
            return;
        }

        _waitingSelect = false;
        _selected?.TrySetResult();
    }

    public async UniTask WaitAsync(CancellationToken token)
    {
        _selected = new UniTaskCompletionSource();
        _waitingSelect = true;
        await _selected.Task.AttachExternalCancellation(token);
    }
}

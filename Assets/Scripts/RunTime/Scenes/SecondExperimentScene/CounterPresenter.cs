using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class CounterPresenter : PresenterBase<CounterModel, CounterView>
{
    [SerializeField] ClayMeshDeformer _deformer;
    [SerializeField] CounterView _view;
    [SerializeField, Min(0)] int _maxCount = 10;
    [SerializeField, Min(0.01f)] float _interval = 1f;
    [SerializeField, Min(0f)] float _moveAmount = 0.01f;

    Func<UniTask> _onCountMax;
    Func<int, UniTask> _onSpecificCount;

    void Awake()
    {
        Bind(new CounterModel(_maxCount, _interval, _moveAmount), _view);
        ShowCount();
    }

    void OnEnable()
    {
        if (Model == null)
        {
            return;
        }

        Model.Reset();
        ShowCount();
    }

    void LateUpdate()
    {
        if (Model == null || Model.IsAllCountted || _deformer == null)
        {
            return;
        }

        if (!Model.Tick(Time.deltaTime, _deformer.AbsoluteMovement))
        {
            return;
        }

        ShowCount();
        _onSpecificCount?.Invoke(Model.Count).Forget();
        if (Model.IsAllCountted)
        {
            _onCountMax?.Invoke().Forget();
        }
    }

    public void Initialize(Func<UniTask> onCountMax, Func<int, UniTask> onSpecificCount)
    {
        _onCountMax = onCountMax;
        _onSpecificCount = onSpecificCount;
    }

    public bool IsAllCountted()
    {
        return Model != null && Model.IsAllCountted;
    }

    void ShowCount()
    {
        if (View == null || Model == null)
        {
            return;
        }

        View.Show(Model.Count);
    }
}

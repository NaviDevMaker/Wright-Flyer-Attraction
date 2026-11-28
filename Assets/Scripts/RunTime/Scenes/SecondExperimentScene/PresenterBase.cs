using UnityEngine;

public abstract class PresenterBase<TModel, TView> : MonoBehaviour
    where TModel : ModelBase
    where TView : ViewBase
{
    protected TModel Model { get; private set; }
    protected TView View { get; private set; }

    protected void Bind(TModel model, TView view)
    {
        Model = model;
        View = view;
    }
}

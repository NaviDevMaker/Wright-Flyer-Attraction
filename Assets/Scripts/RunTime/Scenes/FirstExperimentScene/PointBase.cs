using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class PointBase : XRSimpleInteractable
{
    [FormerlySerializedAs("_targetObject")]
    [SerializeField] GameObject _pointTargetObj;
    [SerializeField] Color _pointingColor = Color.red;

    Material _material;
    Color _defaultColor;

    protected override void Awake()
    {
        base.Awake();
        if (_pointTargetObj == null)
        {
            _pointTargetObj = gameObject;
        }

        var targetRenderer = _pointTargetObj.GetComponent<Renderer>();
        if (targetRenderer == null)
        {
            targetRenderer = _pointTargetObj.GetComponentInChildren<Renderer>();
        }

        if (targetRenderer == null)
        {
            Debug.LogWarning("[PointBase] 色を変えるRendererが見つかりません。", this);
            return;
        }

        _material = targetRenderer.material;
        _defaultColor = _material.color;
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        ApplyColor();
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        ApplyColor();
    }

    public void RefreshColor()
    {
        ApplyColor();
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        Debug.Log($"[PointBase] 決定が押されました: {name}", this);
    }

    void ApplyColor()
    {
        if (_material == null)
        {
            return;
        }

        _material.color = isHovered ? _pointingColor : _defaultColor;
    }
}

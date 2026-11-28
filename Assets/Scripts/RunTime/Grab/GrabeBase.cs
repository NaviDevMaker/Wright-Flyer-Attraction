using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class GrabeBase : XRGrabInteractable
{
    [SerializeField] GameObject _targetObject;
    [SerializeField] Color _inRangeColor = Color.red;

    Material _material;
    Color _defaultColor;

    protected override void Awake()
    {
        base.Awake();
        if (_targetObject == null)
        {
            _targetObject = gameObject;
        }

        var targetRenderer = _targetObject.GetComponent<Renderer>();
        if (targetRenderer == null)
        {
            targetRenderer = _targetObject.GetComponentInChildren<Renderer>();
        }

        if (targetRenderer == null)
        {
            Debug.LogWarning("[GrabeBase] 色を変えるRendererが見つかりません。", this);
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

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        ApplyColor();
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        ApplyColor();
    }

    void ApplyColor()
    {
        if (_material == null)
        {
            return;
        }

        bool showInRangeColor = isHovered && !isSelected;
        _material.color = showInRangeColor ? _inRangeColor : _defaultColor;
    }
}

using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using WrightFliyer.OutoGame.Dialog;

public class UIPointer : PointBase
{
    const float FallbackDistance = 1f;
    const float MaxStickDistance = 2f;
    const float ColliderThickness = 0.02f;

    UniTaskCompletionSource _confirmSource;
    BoxCollider _box;

    protected override void Awake()
    {
        base.Awake();
        _box = GetComponent<BoxCollider>();
        if (_box == null)
        {
            _box = gameObject.AddComponent<BoxCollider>();
        }

        _box.enabled = false;
    }

    public UniTask WaitUntilConfirmAsync()
    {
        if (!StickToCamera())
        {
            return UniTask.CompletedTask;
        }

        _box.enabled = true;
        _confirmSource = new UniTaskCompletionSource();
        return _confirmSource.Task;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        _confirmSource?.TrySetResult();
        _confirmSource = null;
        if (_box != null)
        {
            _box.enabled = false;
        }
    }

    bool StickToCamera()
    {
        Camera camera = ResolveCamera();
        if (camera == null)
        {
            Debug.LogWarning("[UIPointer] カメラが見つかりません。", this);
            return false;
        }

        float distance = ResolveDistance(camera);
        float height;
        float width;
        if (camera.orthographic)
        {
            height = camera.orthographicSize * 2f;
            width = height * Mathf.Max(camera.aspect, 0.01f);
        }
        else
        {
            height = 2f * distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            width = height * Mathf.Max(camera.aspect, 0.01f);
        }

        transform.SetParent(camera.transform, false);
        transform.localRotation = Quaternion.identity;
        transform.localPosition = new Vector3(0f, 0f, distance);
        transform.localScale = Vector3.one;
        _box.center = Vector3.zero;
        _box.size = new Vector3(width, height, ColliderThickness);
        return true;
    }

    Camera ResolveCamera()
    {
        if (XROriginProvider.instance != null
            && XROriginProvider.instance.Origin != null
            && XROriginProvider.instance.Origin.Camera != null)
        {
            return XROriginProvider.instance.Origin.Camera;
        }

        Canvas canvas = DialogManager.instance != null ? DialogManager.instance.DialogCanvas : null;
        if (canvas != null && canvas.worldCamera != null)
        {
            return canvas.worldCamera;
        }

        return Camera.main;
    }

    float ResolveDistance(Camera camera)
    {
        float near = camera.nearClipPlane + 0.05f;
        Canvas canvas = DialogManager.instance != null ? DialogManager.instance.DialogCanvas : null;
        float distance = canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera
            ? canvas.planeDistance
            : FallbackDistance;
        return Mathf.Clamp(distance, near, Mathf.Max(MaxStickDistance, near));
    }
}

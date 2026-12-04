using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 指定したCameraとの初期オフセットと回転を常に維持し、
/// 見た目が常に同じになるように追従するクラス
/// </summary>
public class CameraChaser : MonoBehaviour
{
    [Header("追従するカメラ")]
    [FormerlySerializedAs("targetCamera")]
    [SerializeField]
    Camera _targetCamera;

    Vector3 initialOffset;
    Quaternion initialRotation;
    Camera _followedCamera;
    [SerializeField] bool initialized = false;

    Camera targetCamera
    {
        get
        {
            if (_targetCamera != null)
            {
                return _targetCamera;
            }

            var origin = XROriginProvider.instance != null ? XROriginProvider.instance.Origin : null;
            return origin != null ? origin.Camera : null;
        }
    }

    void Update()
    {
        var camera = targetCamera;
        if (camera == null)
        {
            return;
        }

        if (_followedCamera != camera)
        {
            initialOffset = transform.position - camera.transform.position;
            initialRotation = Quaternion.Inverse(camera.transform.rotation) * transform.rotation;
            _followedCamera = camera;
            initialized = true;
        }

        transform.position = camera.transform.position + camera.transform.rotation * initialOffset;
        transform.rotation = camera.transform.rotation * initialRotation;
    }
}

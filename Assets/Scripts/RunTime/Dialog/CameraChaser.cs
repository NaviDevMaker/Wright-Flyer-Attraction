using UnityEngine;

/// <summary>
/// 指定したCameraとの初期オフセットと回転を常に維持し、
/// 見た目が常に同じになるように追従するクラス
/// </summary>
public class CameraChaser : MonoBehaviour
{
    [Header("追従するカメラ")]
    [SerializeField] 
    private Camera targetCamera;

    private Vector3 initialOffset;
    private Quaternion initialRotation;
    [SerializeField] private bool initialized = false;

    void Start()
    {
        if (targetCamera == null)
        {
            Debug.LogWarning("[CameraChaser] 追従するCameraが指定されていません。");
            enabled = false;
            return;
        }

        // ゲーム開始時のカメラとこのオブジェクトの相対的な位置＆回転を記録
        initialOffset = transform.position - targetCamera.transform.position;
        // カメラの回転に対する相対回転を記録
        initialRotation = Quaternion.Inverse(targetCamera.transform.rotation) * transform.rotation;

        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        // カメラの現在の位置＆回転から、開始時のオフセット＆回転を維持
        transform.position = targetCamera.transform.position + targetCamera.transform.rotation * initialOffset;
        transform.rotation = targetCamera.transform.rotation * initialRotation;
        Debug.Log(
       $"Camera Y: {targetCamera.transform.position.y:F3}, " +
       $"Object Y: {transform.position.y:F3}");
    }
}
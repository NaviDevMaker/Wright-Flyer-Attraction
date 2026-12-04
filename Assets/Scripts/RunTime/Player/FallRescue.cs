using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Gravity;

[DisallowMultipleComponent]
public class FallRescue : MonoBehaviour
{
    [SerializeField] float _aboveHead = 100f;
    [SerializeField] float _clearance = 0.1f;
    [SerializeField] float _sinkAllowance = 0.2f;

    readonly RaycastHit[] _hits = new RaycastHit[4];

    XROrigin _origin;
    GravityProvider _gravity;

    void Awake()
    {
        _origin = GetComponent<XROrigin>();
        _gravity = GetComponentInChildren<GravityProvider>(true);
    }

    void LateUpdate()
    {
        Transform head = _origin != null && _origin.Camera != null ? _origin.Camera.transform : transform;
        Vector3 start = head.position + Vector3.up * _aboveHead;
        float distance = _aboveHead + 5f;
        int count = Physics.RaycastNonAlloc(
            start,
            Vector3.down,
            _hits,
            distance,
            LayerUtiliys.GetMask.Ground,
            QueryTriggerInteraction.Ignore);
        if (count <= 0)
        {
            return;
        }

        int closest = 0;
        float closestDistance = _hits[0].distance;
        for (int i = 1; i < count; i++)
        {
            if (_hits[i].distance < closestDistance)
            {
                closest = i;
                closestDistance = _hits[i].distance;
            }
        }

        float groundY = _hits[closest].point.y;
        if (transform.position.y >= groundY - _sinkAllowance)
        {
            return;
        }

        Vector3 position = transform.position;
        position.y = groundY + _clearance;
        transform.position = position;
        if (_gravity != null)
        {
            _gravity.ResetFallForce();
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Grab または Point の選択中に、接触位置の周囲のメッシュをドラッグ差分だけ変形させる。
/// オブジェクト自体の追従は止める。頂点の移動量はドラッグ開始位置からの総移動量で、deltaTime は使わない。
/// </summary>
[DisallowMultipleComponent]
public class ClayMeshDeformer : MonoBehaviour
{
    const float FarInteractionDistance = 0.2f;
    const float SurfaceMatchDistance = 0.2f;

    [Header("変形")]
    [SerializeField, Min(0.001f)] float _radius = 0.15f;
    [SerializeField, Min(0f)] float _strength = 1f;
    [SerializeField, Min(0f)] float _falloff = 1f;
    [SerializeField, Min(0f)] float _maxDisplacement = 0f;
    [SerializeField, Min(0f)] float _resetAmount = 0.01f;
    [SerializeField, Min(0.01f)] float _movementSampleInterval = 0.05f;

    [Header("参照")]
    [SerializeField] XRBaseInteractable _interactable;
    [SerializeField] MeshFilter _meshFilter;
    [SerializeField] MeshCollider _meshCollider;

    [Header("Grab")]
    [SerializeField] bool _disableObjectFollow = true;
    [SerializeField] bool _updateColliderDuringDrag;

    readonly List<WeightedVertex> _affected = new List<WeightedVertex>(64);
    readonly List<Collider> _surfaceColliders = new List<Collider>(4);

    XRBaseInteractable[] _interactables = Array.Empty<XRBaseInteractable>();
    GrabFollowState[] _grabStates = Array.Empty<GrabFollowState>();
    Transform _meshTransform;
    Renderer _renderer;
    Rigidbody _rigidbody;
    Mesh _mesh;
    Vector3[] _vertices;
    Vector3[] _restVertices;
    Vector3[] _strokeVertices;
    bool _hasTangents;

    bool _dragging;
    IXRSelectInteractor _activeInteractor;
    IXRInteractable _activeInteractable;
    Vector3 _contactWorld;
    Vector3 _dragOriginWorld;
    Vector3 _previousControllerPosition;
    float _movementSampleTimer;
    bool _sampleAlongRay;
    Transform _rayOrigin;
    float _lockedRayDistance;
    bool _hasContact;
    bool _warnedConvexCollider;
    bool _stopped = true;

    public float AbsoluteMovement { get; private set; }

    struct WeightedVertex
    {
        public int Index;
        public float Weight;
    }

    struct GrabFollowState
    {
        public XRGrabInteractable Grab;
        public bool TrackPosition;
        public bool TrackRotation;
        public bool TrackScale;
        public bool ThrowOnDetach;
    }

    void Awake()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        CacheReferences();
        CreateMeshInstance();
    }

    void OnEnable()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (_mesh == null)
        {
            CacheReferences();
            CreateMeshInstance();
        }

        DisableObjectFollow();
        Subscribe();
    }

    void OnDisable()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        EndDrag(refreshCollider: true);
        Unsubscribe();
        RestoreObjectFollow();
    }

    void OnDestroy()
    {
        if (_mesh != null)
        {
            Destroy(_mesh);
            _mesh = null;
        }
    }

    public void Stop()
    {
        _stopped = true;
        EndDrag(refreshCollider: _dragging);
    }

    public void Restart()
    {
        _stopped = false;
    }

    void LateUpdate()
    {
        if (_stopped)
        {
            if (_dragging)
            {
                EndDrag(refreshCollider: true);
            }

            AbsoluteMovement = 0f;
            return;
        }

        if (!_dragging)
        {
            AbsoluteMovement = 0f;
            return;
        }

        if (_activeInteractor == null || !_activeInteractor.isSelectActive)
        {
            EndDrag(refreshCollider: true);
            return;
        }

        HoldRigidbody();

        if (!TrySampleDragPoint(out Vector3 dragPoint))
        {
            return;
        }

        _movementSampleTimer += Time.deltaTime;
        if (_movementSampleTimer >= _movementSampleInterval)
        {
            _movementSampleTimer -= _movementSampleInterval;
            float moved = (dragPoint - _previousControllerPosition).magnitude;
            _previousControllerPosition = dragPoint;
            AbsoluteMovement = moved >= _resetAmount ? moved : 0f;
        }

        ApplyDrag(dragPoint - _dragOriginWorld);
    }

    void CacheReferences()
    {
        if (_meshFilter == null)
        {
            _meshFilter = GetComponent<MeshFilter>();
        }

        if (_meshFilter == null)
        {
            _meshFilter = GetComponentInChildren<MeshFilter>();
        }

        _meshTransform = _meshFilter != null ? _meshFilter.transform : transform;
        _renderer = _meshTransform.GetComponent<Renderer>();

        if (_interactable != null)
        {
            _interactables = new[] { _interactable };
        }
        else
        {
            var onSelf = GetComponents<XRBaseInteractable>();
            if (onSelf.Length > 0)
            {
                _interactables = onSelf;
            }
            else
            {
                var parent = GetComponentInParent<XRBaseInteractable>();
                _interactables = parent != null ? new[] { parent } : Array.Empty<XRBaseInteractable>();
            }
        }

        if (_meshCollider == null && _meshFilter != null)
        {
            _meshCollider = _meshFilter.GetComponent<MeshCollider>();
        }

        _surfaceColliders.Clear();
        AddColliders(_meshTransform);
        for (int i = 0; i < _interactables.Length; i++)
        {
            AddColliders(_interactables[i].transform);
        }

        _rigidbody = GetComponent<Rigidbody>();
        if (_rigidbody == null)
        {
            _rigidbody = GetComponentInParent<Rigidbody>();
        }

        if (_interactables.Length == 0)
        {
            Debug.LogWarning("[ClayMeshDeformer] Grab または Point の Interactable が見つかりません。", this);
        }
    }

    void AddColliders(Transform target)
    {
        if (target == null)
        {
            return;
        }

        var colliders = target.GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (!_surfaceColliders.Contains(colliders[i]))
            {
                _surfaceColliders.Add(colliders[i]);
            }
        }
    }

    void CreateMeshInstance()
    {
        if (_mesh != null || _meshFilter == null)
        {
            if (_meshFilter == null)
            {
                Debug.LogWarning("[ClayMeshDeformer] MeshFilter が見つかりません。", this);
            }

            return;
        }

        Mesh source = _meshFilter.sharedMesh;
        if (source == null)
        {
            Debug.LogWarning("[ClayMeshDeformer] Mesh が割り当てられていません。", this);
            return;
        }

        if (!source.isReadable)
        {
            Debug.LogError("[ClayMeshDeformer] Mesh の Read/Write Enabled を有効にしてください。", this);
            return;
        }

        _mesh = Instantiate(source);
        _mesh.name = source.name + " (Deformed)";
        _mesh.MarkDynamic();
        _meshFilter.mesh = _mesh;

        _vertices = _mesh.vertices;
        _restVertices = (Vector3[])_vertices.Clone();
        _strokeVertices = (Vector3[])_vertices.Clone();
        _hasTangents = source.tangents != null
            && source.tangents.Length == source.vertexCount
            && source.uv != null
            && source.uv.Length == source.vertexCount;
    }

    void Subscribe()
    {
        for (int i = 0; i < _interactables.Length; i++)
        {
            _interactables[i].selectEntered.AddListener(OnSelectEntered);
            _interactables[i].selectExited.AddListener(OnSelectExited);
        }
    }

    void Unsubscribe()
    {
        for (int i = 0; i < _interactables.Length; i++)
        {
            if (_interactables[i] == null)
            {
                continue;
            }

            _interactables[i].selectEntered.RemoveListener(OnSelectEntered);
            _interactables[i].selectExited.RemoveListener(OnSelectExited);
        }
    }

    void DisableObjectFollow()
    {
        if (!_disableObjectFollow)
        {
            return;
        }

        if (_grabStates.Length == 0)
        {
            int count = 0;
            for (int i = 0; i < _interactables.Length; i++)
            {
                if (_interactables[i] is XRGrabInteractable)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return;
            }

            _grabStates = new GrabFollowState[count];
            int index = 0;
            for (int i = 0; i < _interactables.Length; i++)
            {
                if (_interactables[i] is not XRGrabInteractable grab)
                {
                    continue;
                }

                _grabStates[index] = new GrabFollowState
                {
                    Grab = grab,
                    TrackPosition = grab.trackPosition,
                    TrackRotation = grab.trackRotation,
                    TrackScale = grab.trackScale,
                    ThrowOnDetach = grab.throwOnDetach
                };
                index++;
            }
        }

        for (int i = 0; i < _grabStates.Length; i++)
        {
            XRGrabInteractable grab = _grabStates[i].Grab;
            if (grab == null)
            {
                continue;
            }

            grab.trackPosition = false;
            grab.trackRotation = false;
            grab.trackScale = false;
            grab.throwOnDetach = false;
        }
    }

    void RestoreObjectFollow()
    {
        for (int i = 0; i < _grabStates.Length; i++)
        {
            var state = _grabStates[i];
            if (state.Grab == null)
            {
                continue;
            }

            state.Grab.trackPosition = state.TrackPosition;
            state.Grab.trackRotation = state.TrackRotation;
            state.Grab.trackScale = state.TrackScale;
            state.Grab.throwOnDetach = state.ThrowOnDetach;
        }

        _grabStates = Array.Empty<GrabFollowState>();
    }

    void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (_stopped || _dragging || _vertices == null)
        {
            return;
        }

        DisableObjectFollow();
        BeginDrag(args.interactableObject, args.interactorObject);
    }

    void OnSelectExited(SelectExitEventArgs args)
    {
        if (!_dragging || args.interactorObject != _activeInteractor)
        {
            return;
        }

        EndDrag(refreshCollider: true);
    }

    void BeginDrag(IXRInteractable interactable, IXRSelectInteractor interactor)
    {
        _activeInteractable = interactable;
        _activeInteractor = interactor;
        _contactWorld = GetContactPoint(interactor);
        _hasContact = true;
        _sampleAlongRay = TryLockRay(interactor, _contactWorld);

        if (!TrySampleDragPoint(out _dragOriginWorld))
        {
            _dragOriginWorld = _contactWorld;
        }

        _previousControllerPosition = _dragOriginWorld;
        _movementSampleTimer = 0f;

        Array.Copy(_vertices, _strokeVertices, _vertices.Length);
        CollectAffectedVertices();
        HoldRigidbody();
        _dragging = true;
    }

    void EndDrag(bool refreshCollider)
    {
        bool wasDragging = _dragging;
        _dragging = false;
        AbsoluteMovement = 0f;
        _movementSampleTimer = 0f;
        _activeInteractor = null;
        _activeInteractable = null;
        _sampleAlongRay = false;
        _rayOrigin = null;

        if (wasDragging && refreshCollider)
        {
            RefreshMeshCollider();
        }
    }

    void CollectAffectedVertices()
    {
        _affected.Clear();
        float radius = Mathf.Max(_radius, 0.0001f);
        float radiusSqr = radius * radius;

        for (int i = 0; i < _vertices.Length; i++)
        {
            Vector3 world = _meshTransform.TransformPoint(_strokeVertices[i]);
            float sqr = (world - _contactWorld).sqrMagnitude;
            if (sqr > radiusSqr)
            {
                continue;
            }

            float weight = 1f;
            if (_falloff > 0f)
            {
                float normalized = Mathf.Sqrt(sqr) / radius;
                weight = Mathf.Pow(1f - normalized, _falloff);
            }

            if (weight <= 0f)
            {
                continue;
            }

            _affected.Add(new WeightedVertex
            {
                Index = i,
                Weight = weight
            });
        }
    }

    void ApplyDrag(Vector3 worldDelta)
    {
        if (_affected.Count == 0 || _strength <= 0f || worldDelta.sqrMagnitude <= 0f)
        {
            return;
        }

        Vector3 localDelta = _meshTransform.InverseTransformVector(worldDelta * _strength);
        bool limited = _maxDisplacement > 0f;
        float limit = _maxDisplacement;
        float limitSqr = limit * limit;

        for (int i = 0; i < _affected.Count; i++)
        {
            int index = _affected[i].Index;
            Vector3 candidate = _strokeVertices[index] + localDelta * _affected[i].Weight;
            if (limited)
            {
                candidate = ClampFromRest(index, candidate, limit, limitSqr);
            }

            _vertices[index] = candidate;
        }

        WriteMesh();
        if (_updateColliderDuringDrag)
        {
            RefreshMeshCollider();
        }
    }

    Vector3 ClampFromRest(int index, Vector3 candidate, float limit, float limitSqr)
    {
        Vector3 restWorld = _meshTransform.TransformPoint(_restVertices[index]);
        Vector3 candidateWorld = _meshTransform.TransformPoint(candidate);
        Vector3 offset = candidateWorld - restWorld;
        if (offset.sqrMagnitude <= limitSqr)
        {
            return candidate;
        }

        candidateWorld = restWorld + offset.normalized * limit;
        return _meshTransform.InverseTransformPoint(candidateWorld);
    }

    void WriteMesh()
    {
        _mesh.SetVertices(_vertices);
        _mesh.RecalculateNormals();
        if (_hasTangents)
        {
            _mesh.RecalculateTangents();
        }

        _mesh.RecalculateBounds();
    }

    void HoldRigidbody()
    {
        if (!_disableObjectFollow || _rigidbody == null || _rigidbody.isKinematic)
        {
            return;
        }

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    Vector3 GetContactPoint(IXRSelectInteractor interactor)
    {
        if (interactor is XRRayInteractor ray
            && ray.TryGetCurrent3DRaycastHit(out RaycastHit rayHit)
            && IsTargetCollider(rayHit.collider))
        {
            return rayHit.point;
        }

        if (interactor is IXRRayProvider rayProvider && IsNearSurface(rayProvider.rayEndPoint))
        {
            return rayProvider.rayEndPoint;
        }

        Vector3 probe = interactor.transform.position;
        Transform attach = interactor.GetAttachTransform(_activeInteractable);
        if (attach != null)
        {
            probe = attach.position;
        }

        if (TryRaycastSurface(probe, out Vector3 surfacePoint))
        {
            return surfacePoint;
        }

        if (_renderer != null)
        {
            return _renderer.bounds.ClosestPoint(probe);
        }

        return probe;
    }

    bool TryLockRay(IXRSelectInteractor interactor, Vector3 contact)
    {
        if (interactor is not IXRRayProvider rayProvider)
        {
            return false;
        }

        if (Vector3.Distance(interactor.transform.position, contact) <= FarInteractionDistance)
        {
            return false;
        }

        Transform origin = rayProvider.GetOrCreateRayOrigin();
        if (origin == null)
        {
            return false;
        }

        Vector3 direction = origin.forward;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return false;
        }

        direction.Normalize();
        _rayOrigin = origin;
        _lockedRayDistance = Mathf.Max(Vector3.Dot(contact - origin.position, direction), 0.05f);
        return true;
    }

    bool TrySampleDragPoint(out Vector3 worldPoint)
    {
        if (_sampleAlongRay && _rayOrigin != null)
        {
            Vector3 direction = _rayOrigin.forward;
            if (direction.sqrMagnitude > 0.0001f)
            {
                worldPoint = _rayOrigin.position + direction.normalized * _lockedRayDistance;
                return true;
            }
        }

        if (_activeInteractor != null)
        {
            Transform attach = _activeInteractor.GetAttachTransform(_activeInteractable);
            if (attach != null)
            {
                worldPoint = attach.position;
                return true;
            }

            if (_activeInteractor.transform != null)
            {
                worldPoint = _activeInteractor.transform.position;
                return true;
            }
        }

        worldPoint = default;
        return false;
    }

    bool TryRaycastSurface(Vector3 origin, out Vector3 point)
    {
        Vector3 center = _renderer != null ? _renderer.bounds.center : _meshTransform.position;
        Vector3 toCenter = center - origin;
        float distance = toCenter.magnitude;
        point = default;
        if (distance < 0.0001f || _surfaceColliders.Count == 0)
        {
            return false;
        }

        Ray ray = new Ray(origin, toCenter / distance);
        float best = float.MaxValue;
        bool found = false;
        float maxDistance = distance + Mathf.Max(_radius, 0.05f);
        for (int i = 0; i < _surfaceColliders.Count; i++)
        {
            Collider collider = _surfaceColliders[i];
            if (collider == null || !collider.enabled)
            {
                continue;
            }

            if (collider.Raycast(ray, out RaycastHit hit, maxDistance) && hit.distance < best)
            {
                best = hit.distance;
                point = hit.point;
                found = true;
            }
        }

        return found;
    }

    bool IsNearSurface(Vector3 worldPoint)
    {
        if (_renderer != null)
        {
            return Vector3.Distance(_renderer.bounds.ClosestPoint(worldPoint), worldPoint) <= SurfaceMatchDistance;
        }

        for (int i = 0; i < _surfaceColliders.Count; i++)
        {
            Collider collider = _surfaceColliders[i];
            if (collider == null || collider is MeshCollider { convex: false })
            {
                continue;
            }

            if (Vector3.Distance(collider.ClosestPoint(worldPoint), worldPoint) <= SurfaceMatchDistance)
            {
                return true;
            }
        }

        return false;
    }

    bool IsTargetCollider(Collider collider)
    {
        if (collider == null)
        {
            return false;
        }

        if (_surfaceColliders.Contains(collider))
        {
            return true;
        }

        Transform hitTransform = collider.transform;
        if (hitTransform == _meshTransform || hitTransform.IsChildOf(_meshTransform))
        {
            return true;
        }

        for (int i = 0; i < _interactables.Length; i++)
        {
            Transform interactableTransform = _interactables[i].transform;
            if (hitTransform == interactableTransform || hitTransform.IsChildOf(interactableTransform))
            {
                return true;
            }
        }

        return false;
    }

    void RefreshMeshCollider()
    {
        if (_meshCollider == null || _mesh == null)
        {
            return;
        }

        if (_meshCollider.convex && _vertices != null && _vertices.Length > 255)
        {
            if (!_warnedConvexCollider)
            {
                _warnedConvexCollider = true;
                Debug.LogWarning("[ClayMeshDeformer] 頂点数が多いため Convex の MeshCollider は更新できません。Convex を外してください。", this);
            }

            return;
        }

        _meshCollider.sharedMesh = null;
        _meshCollider.sharedMesh = _mesh;
    }

    [ContextMenu("変形を元に戻す")]
    void ResetDeformation()
    {
        if (!Application.isPlaying || _vertices == null || _restVertices == null || _mesh == null)
        {
            return;
        }

        EndDrag(refreshCollider: false);
        Array.Copy(_restVertices, _vertices, _restVertices.Length);
        WriteMesh();
        RefreshMeshCollider();
    }

    void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying && _hasContact ? _contactWorld : transform.position;
        Gizmos.color = new Color(0.2f, 0.75f, 1f, 0.9f);
        Gizmos.DrawWireSphere(center, Mathf.Max(_radius, 0f));
    }
}

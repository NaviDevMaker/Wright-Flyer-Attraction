using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Environment
{
    public class GroundMoveManager : MonoBehaviour
    {
        [SerializeField] List<GameObject> _grounds = new();
        [SerializeField] float _moveSpeed = 14f;
        [Header("ç≈ëÂílÇÃí≤êÆ")]
        [SerializeField] float _adjust = 0.8f;
        Func<bool> _canMove;
        float _targetZ;
        bool _hasTarget;

        public void Initialize(Func<bool> canMove)
        {
            _canMove = canMove;
            _grounds.RemoveAll(ground => ground == null);
            if (_grounds.Count == 0)
            {
                CollectGrounds();
            }

            CacheTarget();
        }

        void Update()
        {
            if (_canMove == null || !_canMove() || _grounds.Count == 0)
            {
                return;
            }

            Move();
        }

        void CollectGrounds()
        {
            Collider[] colliders = FindObjectsByType<Collider>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < colliders.Length; i++)
            {
                GameObject ground = colliders[i].gameObject;
                if (ground.layer != LayerUtiliys.NameToLayer.Ground || HasGroundParent(ground.transform))
                {
                    continue;
                }

                if (_grounds.Contains(ground))
                {
                    continue;
                }

                _grounds.Add(ground);
            }
        }

        static bool HasGroundParent(Transform target)
        {
            Transform parent = target.parent;
            while (parent != null)
            {
                if (parent.gameObject.layer == LayerUtiliys.NameToLayer.Ground)
                {
                    return true;
                }

                parent = parent.parent;
            }

            return false;
        }

        void Move()
        {
            float delta = _moveSpeed * Time.deltaTime;
            for (int i = 0; i < _grounds.Count; i++)
            {
                GameObject ground = _grounds[i];
                if (ground == null)
                {
                    continue;
                }

                Vector3 position = ground.transform.position;
                position.z -= delta;
                ground.transform.position = position;
            }

            Wrap();
        }

        void Wrap()
        {
            for (int i = 0; i < _grounds.Count; i++)
            {
                GameObject lowest = FindExtreme(true);
                GameObject highest = FindExtreme(false);
                if (lowest == null || highest == null)
                {
                    return;
                }

                if (!_hasTarget)
                {
                    CacheTarget();
                }

                if (!_hasTarget || lowest.transform.position.z > _targetZ)
                {
                    return;
                }

                Vector3 position = lowest.transform.position;
                position.z = highest.transform.position.z + GetSizeZ(highest);
                lowest.transform.position = position;
                _hasTarget = false;
            }
        }

        void CacheTarget()
        {
            GameObject lowest = FindExtreme(true);
            if (lowest == null)
            {
                _hasTarget = false;
                return;
            }

            _targetZ = GetTargetZ(lowest.transform.position.z, GetSizeZ(lowest));
            _hasTarget = true;
        }

        GameObject FindExtreme(bool lowest)
        {
            GameObject found = null;
            float extremeZ = 0f;
            for (int i = 0; i < _grounds.Count; i++)
            {
                GameObject ground = _grounds[i];
                if (ground == null)
                {
                    continue;
                }

                float z = ground.transform.position.z;
                if (found == null || (lowest ? z < extremeZ : z > extremeZ))
                {
                    found = ground;
                    extremeZ = z;
                }
            }

            return found;
        }
        float GetTargetZ(float lowestPosZ,float boundsZ)
        {
            return _adjust*(lowestPosZ - boundsZ);
        }
        static float GetSizeZ(GameObject ground)
        {
            Collider collider = ground.GetComponent<Collider>();
            if (collider != null)
            {
                return collider.bounds.size.z;
            }

            Renderer renderer = ground.GetComponent<Renderer>();
            if (renderer != null)
            {
                return renderer.bounds.size.z;
            }

            return 0f;
        }
    }
}

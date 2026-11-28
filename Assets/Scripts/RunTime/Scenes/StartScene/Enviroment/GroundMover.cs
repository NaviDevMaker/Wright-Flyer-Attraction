using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace Game.Environment
{
    [RequireComponent(typeof(MeshCollider))]
    public class GroundMover : MonoBehaviour
    {
        [Header("’n–Ê‚ÌˆÚ“®‘¬“x")]
        [SerializeField] float _moveSpeed;

        Vector3 _startPos;
        Vector3 _targetPos;
        public Func<bool> OnConversationState;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
   
        public void Initilaize(Func<bool> onConversationState)
        {
            Setup();
            OnConversationState = onConversationState;
        }
        // Update is called once per frame
        void Update()
        {
            if (OnConversationState == null || !OnConversationState()) return;
            GroundMove();
        }

        void GroundMove()
        {
            var current = transform.position;
            var move = _moveSpeed * Time.deltaTime;
            var next = current;
            next.z -= move;
            var lerp = Vector3.Lerp(current, next, move);
            transform.position = lerp;
            if ((_targetPos - transform.position).sqrMagnitude <= 0.01f || 
                    _targetPos.z >= transform.position.z) SetToStarsPos();
        }


        void SetToStarsPos()
        {
            transform.position = _startPos;
        }
        void Setup()
        {
            _startPos = transform.position; 
            var col = GetComponent<MeshCollider>();
            var bounds = col.bounds;
            var z = bounds.size.z;
            var _targetAmountZ = z / 2;
            _targetPos = _startPos - (Vector3.forward  * _targetAmountZ);
        }
    }

}


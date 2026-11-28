using UnityEngine;
using UnityEngine.Events;

namespace WrightFliyer.InGame.Event
{
    public class DistanceEventTrigger : EventTriggerBase
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        
        [SerializeField] bool _hasTriggered = false;

        public override void Initialize(UnityAction customEvent)
        {
            base.Initialize(customEvent);
            TryInvokeIfPlayerOverlaps();
        }

        protected override void InvokeEvent()
        {
            if (_hasTriggered) return;
            Debug.Log("最初のイベントが発火されました");
            base.InvokeEvent();
            _hasTriggered = true;

        }

        void Update()
        {
            TryInvokeIfPlayerOverlaps();
        }

        void TryInvokeIfPlayerOverlaps()
        {
            if (_hasTriggered || _targetEvent == null)
            {
                return;
            }

            if (!IsPlayerOverlapping())
            {
                return;
            }

            Debug.Log("発火しました");
            InvokeEvent();
        }

        bool IsPlayerOverlapping()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null)
            {
                return false;
            }

            Physics.SyncTransforms();
            var center = box.transform.TransformPoint(box.center);
            var halfExtents = Vector3.Scale(box.size * 0.5f, box.transform.lossyScale);
            var hits = Physics.OverlapBox(center, halfExtents, box.transform.rotation, LayerUtiliys.GetMask.Player, QueryTriggerInteraction.Ignore);
            return hits.Length > 0;
        }
    }
}



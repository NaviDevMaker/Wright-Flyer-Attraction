using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace WrightFliyer.InGame.LastFlight
{
    public class GasolineEngine : PointBase
    {
        [SerializeField] RaisedPart _placement = new();
        [SerializeField] CreateEffect _createEffect = new();

        readonly PointSelection _point = new();

        protected override void Awake()
        {
            base.Awake();
            _point.Bind(gameObject);
            _placement.HideRaised(gameObject, gameObject);
            _point.SetReactive(this, false);
        }

        public async UniTask SetEngine()
        {
            await AppearEngine();
            await WaitForPointAsync();
            await MoveToInitialPosition();
            await PlayCreateEffect();
        }

        UniTask AppearEngine()
        {
            return _placement.AppearAsync(gameObject, gameObject, destroyCancellationToken);
        }

        async UniTask WaitForPointAsync()
        {
            _point.SetReactive(this, true);
            await _point.WaitAsync(destroyCancellationToken);
            _point.SetReactive(this, false);
        }

        UniTask MoveToInitialPosition()
        {
            return _placement.MoveToInitialYAsync(transform, null, destroyCancellationToken);
        }

        UniTask PlayCreateEffect()
        {
            return _createEffect.PlayAsync(transform.position, GetInstanceID(), this);
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            _point.OnSelected();
        }
    }
}

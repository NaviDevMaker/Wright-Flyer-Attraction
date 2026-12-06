using UnityEngine;

namespace WrightFliyer.InGame.FirstExperiment
{
    public class BrotherController : ContolleBase<BrotherController>
    {
        ThinkState _thinkState;

        public ThinkState ThinkState => _thinkState;

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        public void Initialize()
        {
            _thinkState = new ThinkState(this);
            ChangeState(_thinkState);
        }
    }
}

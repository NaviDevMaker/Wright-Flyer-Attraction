using UnityEngine;

namespace WrightFliyer.InGame.FirstExperiment
{
    public class ThinkState : StateBase<BrotherController>
    {
        public ThinkState(BrotherController owner) : base(owner)
        {
        }

        public override void OnEnter()
        {
            if (_owner.Animator == null)
            {
                Debug.LogWarning("[ThinkState] Animatorが見つかりません。");
                return;
            }

            ControllerMotion.PlayWithSe(_owner.Animator, _owner.transform, "Think", SEType.Think, _owner.destroyCancellationToken);
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
        }
    }
}

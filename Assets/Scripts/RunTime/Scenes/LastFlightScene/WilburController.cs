using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class WilburController : ContolleBase<WilburController>
    {
        [SerializeField] string _happinessState = "Happiness";

        public void PlayHappiness()
        {
            ControllerMotion.Play(Animator, _happinessState);
        }
    }
}

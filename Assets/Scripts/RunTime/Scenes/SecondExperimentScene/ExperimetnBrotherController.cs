using UnityEngine;

public class ExperimetnBrotherController : MonoBehaviour
{
    [SerializeField] float _duration;
    [SerializeField] WilburContorller _wilburContorller;
    [SerializeField] OliverController _oliverController;

    public float Duration => _duration;
    public WilburContorller WilburContorller => _wilburContorller;
    public OliverController OliverController => _oliverController;

    void Awake()
    {
        if (_wilburContorller == null)
        {
            Debug.LogWarning("[ExperimetnBrotherController] WilburContorllerが設定されていません。", this);
        }
        else
        {
            _wilburContorller.Initialize(_duration, () => ExecuteNextMove(_wilburContorller));
        }

        if (_oliverController == null)
        {
            Debug.LogWarning("[ExperimetnBrotherController] OliverControllerが設定されていません。", this);
        }
        else
        {
            _oliverController.Initialize(_duration, () => ExecuteNextMove(_oliverController));
        }
    }

    void Start()
    {
        ExecuteNextMove(_wilburContorller);
        ExecuteNextMove(_oliverController);
    }

    public void ExecuteNextMove<TPlayer>(SecondBrother<TPlayer> brother) where TPlayer : SecondBrother<TPlayer>
    {
        if (brother == null)
        {
            return;
        }

        brother.ChangeToRandomState();
    }
}

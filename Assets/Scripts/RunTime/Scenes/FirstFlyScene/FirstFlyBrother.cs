using UnityEngine;

public class FirstFlyBrother : ContolleBase<FirstFlyBrother>
{
    [SerializeField] private GriderController _griderController;
    [SerializeField] private float _duration = 3f;
    [field: SerializeField] public string _pullStateName = "Pull";

    Step1State _step1State;
    FlyGriderState _flyGriderState;

    public GriderController GriderController => _griderController;
    public float Duration => _duration;
    public Step1State Step1State => _step1State;
    public FlyGriderState FlyGriderState => _flyGriderState;

    protected override void Awake()
    {
        base.Awake();
        _step1State = new Step1State(this);
        _flyGriderState = new FlyGriderState(this);
    }
}

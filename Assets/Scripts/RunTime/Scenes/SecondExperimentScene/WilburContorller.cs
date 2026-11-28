public class WilburContorller : SecondBrother<WilburContorller>
{
    [State(0)]
    ThinkWalkState<WilburContorller> _thinkWalkState;

    [State(1)]
    TurnPageState _turnPageState;

    public ThinkWalkState<WilburContorller> ThinkWalkState => _thinkWalkState;
    public TurnPageState TurnPageState => _turnPageState;
}

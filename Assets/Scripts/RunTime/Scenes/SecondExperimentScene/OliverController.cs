public class OliverController : SecondBrother<OliverController>
{
    [State(0)]
    ThinkWalkState<OliverController> _thinkWalkState;

    [State(1)]
    WriteState _writeState;

    public ThinkWalkState<OliverController> ThinkWalkState => _thinkWalkState;
    public WriteState WriteState => _writeState;
}

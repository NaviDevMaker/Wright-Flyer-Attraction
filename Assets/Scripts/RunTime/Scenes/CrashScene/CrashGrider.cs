public class CrashGrider : GriderController
{
    public float _currentNormalizedPos { get; private set; }

    protected override void SetupNormalizedPos()
    {
    }

    protected override bool CanChangeSpeed()
    {
        return true;
    }

    protected override bool ShouldResetSplineAtEnd()
    {
        return false;
    }

    protected override void RefreshCurrentNormalizedPos()
    {
        if (_griderCart == null)
        {
            return;
        }

        _currentNormalizedPos = _griderCart.SplinePosition;
    }
}

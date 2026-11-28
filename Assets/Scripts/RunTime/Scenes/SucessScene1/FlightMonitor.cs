using UnityEngine;

public class FlightMonitor : MonoBehaviour
{
    [SerializeField] int _turnCountBorder;
    AutoFlightPlane _autoFlightPlane;

    public void StartFly(AutoFlightPlane plane)
    {
        _autoFlightPlane = plane;
        if (_autoFlightPlane == null)
        {
            Debug.LogWarning("[FlightMonitor] AutoFlightPlaneがアサインされていません。");
            return;
        }

        _autoFlightPlane.StartFly();
    }

    public bool IsTurnCountOverBorder()
    {
        if (_autoFlightPlane == null)
        {
            return false;
        }

        return _autoFlightPlane.TurnCount > _turnCountBorder;
    }
}

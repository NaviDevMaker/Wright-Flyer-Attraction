using Unity.XR.CoreUtils;
using UnityEngine;
using WrightFliyer.OutoGame;

public class XROriginProvider : SingletonMonoBehaviour<XROriginProvider>
{
    XROrigin _origin;

    public XROrigin Origin
    {
        get
        {
            if (_origin == null)
            {
                _origin = FindAnyObjectByType<XROrigin>();
            }

            return _origin;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (instance != null)
        {
            return;
        }

        var marker = new GameObject(nameof(XROriginProvider));
        marker.AddComponent<XROriginProvider>();
    }
}

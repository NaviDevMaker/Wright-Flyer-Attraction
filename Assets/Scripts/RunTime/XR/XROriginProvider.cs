using Unity.XR.CoreUtils;
using UnityEngine;
using WrightFliyer.OutoGame;

public class XROriginProvider : SingletonMonoBehaviour<XROriginProvider>
{
    public XROrigin Origin => XRSession.CurrentOrigin();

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

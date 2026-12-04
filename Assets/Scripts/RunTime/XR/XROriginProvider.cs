using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using WrightFliyer.OutoGame;

public class XROriginProvider : SingletonMonoBehaviour<XROriginProvider>
{
    public XROrigin Origin
    {
        get
        {
            var scene = SceneManager.GetSceneByName(XRSession.OriginSceneName);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return null;
            }

            var roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                var origin = roots[i].GetComponentInChildren<XROrigin>(true);
                if (origin != null)
                {
                    return origin;
                }
            }

            return null;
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

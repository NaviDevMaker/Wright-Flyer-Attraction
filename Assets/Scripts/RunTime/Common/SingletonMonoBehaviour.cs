using UnityEngine;

namespace WrightFliyer.OutoGame
{
    /// <summary>
    /// MonoBehaviour向けシングルトン基底クラス
    /// </summary>
    public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
    {
        public static T instance { get; private set; }

        protected virtual void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = (T)this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            Debug.Log($"Singleton:{gameObject.name}");
        }

        protected virtual void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }
}

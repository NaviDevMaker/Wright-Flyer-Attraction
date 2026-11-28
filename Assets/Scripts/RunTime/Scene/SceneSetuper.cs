using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using WrightFliyer.OutoGame.Dialog;

namespace WrightFliyer.OutoGame.SceneSettting
{
    /// <summary>
    /// シーンセットアップを管理し、シーン遷移時にDialogManagerをセットアップするクラス
    /// 今後様々なセットアップ処理を追加/拡張できる設計
    /// </summary>
    public class SceneSetuper : SingletonMonoBehaviour<SceneSetuper>
    {
        [Header("Dialog Manager (必須)")]
        [Tooltip("DialogManagerをアタッチしてください")]
        [SerializeField]
        private DialogManager dialogManager;
　　　　　
        [Header("Event Manager (任意)")]
        [Tooltip("EventManagerをアタッチする場合はここに。アタッチがなければFindで取得を試みます。")]
        [SerializeField]
        private EventManager eventManager;

        bool _isLoadedFirst = true;
        /// <summary>
        /// サブクラスや機能追加のためにprotected virtual設計
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            if (instance != this)
            {
                return;
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void Start()
        {
            if (instance != this)
            {
                return;
            }

            SetupFadeCamera(SceneManager.GetActiveScene());
            RestartXRInteractionSimulator();
        }

        /// <summary>
        /// DialogManagerやEventManagerなどシーン内の各種マネージャーをセットアップ
        /// </summary>
        protected virtual void SetupManagers()
        {
            Debug.Log("マネージャーをセットアップします");
            SetupDialogManager();
            SetUpEventManager();
          
        }

        /// <summary>
        /// 必要に応じて解除（安全のため）
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        /// <summary>
        /// シーンロード時に呼ばれる
        /// </summary>
        protected virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (instance != this)
            {
                return;
            }

            SetupManagers();
            SetupFadeCamera(scene);
            RestartXRInteractionSimulator();
            if (XROriginSetup.instance == null)
            {
                Debug.LogWarning("[SceneSetuper] XROriginSetupがありません。");
            }
            else
            {
                XROriginSetup.instance.Place(scene.name);
            }
            if(_isLoadedFirst)
            {
                _isLoadedFirst = false;
                return;
            }
            //DeleteXROrigin();
        }

        /// <summary>
        /// DialogManagerやDialogAppearのセットアップ
        /// </summary>
        protected virtual void SetupDialogManager()
        {
            if (dialogManager != null)
            {
                DialogManager.instance.SetupDialogAppearInScene();
            }
            else
            {
                Debug.LogWarning("[SceneSetuper] DialogManagerがセットされていません。Inspectorでアサインしてください。");
            }
        }

        protected virtual void SetupFadeCamera(Scene scene)
        {
            if (Fade.instance == null)
            {
                Debug.LogWarning("[SceneSetuper] Fadeがありません。");
                return;
            }

            Camera sceneCamera = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var camera in root.GetComponentsInChildren<Camera>(true))
                {
                    if (!camera.CompareTag("MainCamera"))
                    {
                        continue;
                    }

                    sceneCamera = camera;
                    break;
                }

                if (sceneCamera != null)
                {
                    break;
                }
            }

            if (sceneCamera == null)
            {
                Debug.LogWarning("[SceneSetuper] MainCameraタグのカメラがシーン内に見つかりません。");
                return;
            }

            Fade.instance.SetCamera(sceneCamera);
        }

        void DeleteXROrigin()
        {
            var origin = XROriginProvider.instance.Origin;
            if (origin != null)
            {
                Destroy(origin.gameObject);
            }
        }

        void RestartXRInteractionSimulator()
        {
            var simulators = FindObjectsByType<XRInteractionSimulator>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var simulator in simulators)
            {
                var simulatorObject = simulator.gameObject;
                simulatorObject.SetActive(false);
                simulatorObject.SetActive(true);
            }
        }

        protected virtual void SetUpEventManager()
        {
            // EventManagerのセットアップ
            if (eventManager != null)
            {
                eventManager.Initialize();
            }
            else
            {
                Debug.LogWarning("[SceneSetuper] EventManagerがセットされていません。Inspectorでアサインするか、シーン内にEventManagerを追加してください。");
            }
        }
    }
}
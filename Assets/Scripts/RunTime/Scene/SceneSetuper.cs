using Cysharp.Threading.Tasks;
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

        string _lastPlacedScene;
        int _lastPlacedFrame = -1;
        int _placementVersion;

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

            Scene activeScene = SceneManager.GetActiveScene();
            PrepareActiveScene(activeScene);
            PlaySceneBgm(activeScene);
        }

        /// <summary>
        /// DialogManagerやEventManagerなどシーン内の各種マネージャーをセットアップ
        /// </summary>
        protected virtual void SetupManagers(Scene scene)
        {
            Debug.Log("マネージャーをセットアップします");
            SetupDialogManager(scene);
            SetUpEventManager(scene);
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

            RemoveExtraAudioListeners(scene);

            if (AudioSceneLoader.IsAudioScene(scene))
            {
                PlaySceneBgm(SceneManager.GetActiveScene());
                return;
            }

            if (XRSession.IsSessionScene(scene) || EffectSceneLoader.IsEffectScene(scene))
            {
                return;
            }

            SetupManagers(scene);
            PrepareActiveScene(scene);
            PlaySceneBgm(scene);
        }

        protected virtual void PlaySceneBgm(Scene scene)
        {
            if (AudioManager.instance == null)
            {
                return;
            }

            bool playWind = scene.name == SceneNames.CrashScene.ToString()
                || scene.name == SceneNames.LastFlightScene.ToString()
                || scene.name == SceneNames.SucessScene1.ToString()
                || scene.name == SceneNames.FirstFlyScene.ToString();
            if (playWind)
            {
                AudioManager.instance.PlayBGM(BGMType.Wind);
                return;
            }

            AudioManager.instance.StopBGM(BGMType.Wind);
        }

        void RemoveExtraAudioListeners(Scene scene)
        {
            Camera[] cameras = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera camera = cameras[i];
                if (camera == null)
                {
                    continue;
                }

                if (camera.CompareTag("MainCamera"))
                {
                    continue;
                }

                if (!camera.TryGetComponent(out AudioListener listener))
                {
                    continue;
                }

                Destroy(listener);
            }
        }

        void PrepareActiveScene(Scene scene)
        {
            XRSession.WhenReady(() =>
            {
                if (instance != this || !scene.IsValid() || !scene.isLoaded)
                {
                    return;
                }

                SetupFadeCamera();
                SetupDialogCamera();
                RestartSimulatorThenPlace(scene);
            });
        }

        void RestartSimulatorThenPlace(Scene scene)
        {
            var version = ++_placementVersion;
            RestartXRInteractionSimulator();
            PlaceAfterSimulator(scene, version).Forget();
        }

        async UniTaskVoid PlaceAfterSimulator(Scene scene, int version)
        {
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            if (instance != this || version != _placementVersion)
            {
                return;
            }

            PlaceScene(scene);
        }

        void PlaceScene(Scene scene)
        {
            if (_lastPlacedScene == scene.name && _lastPlacedFrame == Time.frameCount)
            {
                return;
            }

            if (XROriginSetup.instance == null)
            {
                Debug.LogWarning("[SceneSetuper] XROriginSetupがありません。");
                return;
            }

            if (!XROriginSetup.instance.Place(scene.name))
            {
                return;
            }

            _lastPlacedScene = scene.name;
            _lastPlacedFrame = Time.frameCount;
        }

        /// <summary>
        /// DialogManagerやDialogAppearのセットアップ
        /// </summary>
        protected virtual void SetupDialogManager(Scene scene)
        {
            if (dialogManager != null)
            {
                DialogManager.instance.SetupDialogAppearInScene(scene);
            }
            else
            {
                Debug.LogWarning("[SceneSetuper] DialogManagerがセットされていません。Inspectorでアサインしてください。");
            }
        }

        protected virtual void SetupFadeCamera()
        {
            if (Fade.instance == null)
            {
                Debug.LogWarning("[SceneSetuper] Fadeがありません。");
                return;
            }

            var origin = XROriginProvider.instance.Origin;
            if (origin == null || origin.Camera == null)
            {
                Debug.LogWarning("[SceneSetuper] XR Originのカメラが見つかりません。");
                return;
            }

            Fade.instance.SetCamera(origin.Camera);
        }

        protected virtual void SetupDialogCamera()
        {
            DialogManager manager = DialogManager.instance != null ? DialogManager.instance : dialogManager;
            if (manager == null || manager.DialogCanvas == null)
            {
                Debug.LogWarning("[SceneSetuper] DialogCanvasがありません。");
                return;
            }

            if (XROriginProvider.instance == null)
            {
                Debug.LogWarning("[SceneSetuper] XROriginProviderがありません。");
                return;
            }

            var origin = XROriginProvider.instance.Origin;
            if (origin == null || origin.Camera == null)
            {
                Debug.LogWarning("[SceneSetuper] XR Originのカメラが見つかりません。");
                return;
            }

            manager.DialogCanvas.worldCamera = origin.Camera;
        }

        void RestartXRInteractionSimulator()
        {
#if UNITY_EDITOR
            var simulator = XRInteractionSimulator.instance;
            if (simulator == null)
            {
                return;
            }

            var simulatorObject = simulator.gameObject;
            simulatorObject.SetActive(false);
            simulatorObject.SetActive(true);
#endif
        }

        protected virtual void SetUpEventManager(Scene scene)
        {
            if (eventManager != null)
            {
                eventManager.Initialize(scene);
            }
            else
            {
                Debug.LogWarning("[SceneSetuper] EventManagerがセットされていません。Inspectorでアサインするか、シーン内にEventManagerを追加してください。");
            }
        }
    }
}
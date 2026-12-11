using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
namespace WrightFliyer.OutoGame.Dialog
{
    /// <summary>
    /// DialogAppearの管理と呼び出しを行うマネージャークラス
    /// </summary>
    public class DialogManager : SingletonMonoBehaviour<DialogManager>
    {
        [SerializeField] Canvas _dialogCanvas;

        [SerializeField] GameObject _dialogUIs;
        [SerializeField] TMP_Text _dialogText;
        [SerializeField] TMP_Text _nameText;
        [SerializeField] float _planeDis;
        public Canvas DialogCanvas => _dialogCanvas;
        /// <summary>
        /// 現在アクティブなDialogAppear
        /// </summary>
        DialogAppear CurrentDialogAppear;
        protected override void Awake()
        {
            base.Awake();
            if (instance != this)
            {
                if (_dialogCanvas != null)
                {
                    Destroy(_dialogCanvas.gameObject);
                }
                return;
            }

            if (_dialogCanvas == null) throw new System.Exception("The canvas does't exist!!");
            DontDestroyOnLoad(_dialogCanvas.gameObject);
            _dialogCanvas.planeDistance = _planeDis;
        }
        /// <summary>
        /// DialogAppearのShowメソッドを呼び出す。ダイアログ終了まで待機する。
        /// </summary>
        public async UniTask ShowDialog(DialogStep step, bool isAuto = false)
        {
            if (CurrentDialogAppear == null)
            {
                SetupDialogAppearInScene();
            }

            if (CurrentDialogAppear != null)
            {
                CurrentDialogAppear.ClearTexts();
                await CurrentDialogAppear.ShowAsync(step, isAuto);
            }
            else
            {
                Debug.LogWarning("DialogAppearが見つかりませんでした。");
            }
        }

        public int GetDialogStepCount()
        {
            if (CurrentDialogAppear == null)
            {
                SetupDialogAppearInScene();
            }

            if (CurrentDialogAppear == null)
            {
                return 0;
            }

            return CurrentDialogAppear.DialogDataCount;
        }

        /// <summary>
        /// DialogAppearのHideメソッドを呼び出す
        /// </summary>
        public void HideDialog()
        {
            if (CurrentDialogAppear != null)
            {
                CurrentDialogAppear.Hide();
            }
            else
            {
                Debug.LogWarning("DialogAppearが見つかりませんでした。");
            }
        }

        /// <summary>
        /// シーン内のDialogAppearを取得してcurrentDialogAppearにセットする
        /// （シーン遷移時などで呼び出してください）
        /// </summary>
        public void SetupDialogAppearInScene()
        {
            SetupDialogAppearInScene(SceneManager.GetActiveScene());
        }

        public void SetupDialogAppearInScene(Scene scene)
        {
            CurrentDialogAppear = null;
            DialogAppear[] appears = FindObjectsByType<DialogAppear>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < appears.Length; i++)
            {
                if (appears[i] != null && appears[i].gameObject.scene == scene)
                {
                    CurrentDialogAppear = appears[i];
                    break;
                }
            }

            if (CurrentDialogAppear == null)
            {
                Debug.LogWarning("シーン内にDialogAppearがありません。");
                return;
            }
            CurrentDialogAppear.Initialize(ref _dialogUIs, ref _dialogText, ref _nameText, CreateWaitConfirm());
            HideDialog();
        }

        Func<UniTask> CreateWaitConfirm()
        {
            UIPointer pointer = FindAnyObjectByType<UIPointer>(FindObjectsInactive.Include);
            if (pointer == null)
            {
                var pointerObject = new GameObject(nameof(UIPointer));
                DontDestroyOnLoad(pointerObject);
                pointerObject.AddComponent<BoxCollider>();
                pointer = pointerObject.AddComponent<UIPointer>();
            }

            return () => pointer.WaitUntilConfirmAsync();
        }
    }
}
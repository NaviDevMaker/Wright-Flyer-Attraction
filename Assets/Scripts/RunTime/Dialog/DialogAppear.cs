using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using System;
using System.Linq;

namespace WrightFliyer.OutoGame.Dialog
{
    /// <summary>
    /// Dialog表示管理
    /// </summary>
    public class DialogAppear : MonoBehaviour
    {
        [Tooltip("表示するダイアログデータリスト（@Assets/Data/DialogData）")]
        [SerializeField]
        private List<SceneDialogDataByStep> dialogDataListByStep;

        public int DialogDataCount => dialogDataListByStep == null ? 0 : dialogDataListByStep.Count;


        [Tooltip("Dialog本体（Canvas等）")]
        [SerializeField]
        private GameObject _dialogObject;

        [Tooltip("TextMeshPro(本文用)")]
        [SerializeField]
        private TMP_Text _dialogText;

        [Tooltip("TextMeshPro(名前用)")]
        [SerializeField]
        private TMP_Text _nameText;

        [Tooltip("各文字出力のインターバル(s)")]
        [SerializeField]
        private float charInterval = 0.05f;

        Func<UniTask> _waitConfirm;
        private int currentIndex = 0;
        private bool isDialogActive = false;
        bool _isInitialized = false;
        const int AutoHideMilliseconds = 2000;
        
      

        void Awake()
        {
            if (_dialogObject != null)
            {
                _dialogObject.SetActive(false);
            }
            if (_dialogText != null)
            {
                _dialogText.text = "";
            }
            if (_nameText != null)
            {
                _nameText.text = "";
            }
        }

        /// <summary>
        /// ダイアログ表示開始
        /// </summary>
        //public void Show()
        //{
        //    ShowAsync().Forget();
        //}

        public void Initialize(ref GameObject dialogObject, ref TMP_Text dialogText, ref TMP_Text nameText, Func<UniTask> waitConfirm)
        {
            _waitConfirm = waitConfirm;
            if (_isInitialized) return;
            _dialogObject = dialogObject;
            _dialogText = dialogText;
            _nameText = nameText;
        }
        public async UniTask ShowAsync(DialogStep step, bool isAuto = false)
        {
            await ShowRoutineAsync(step, isAuto);
        }

        private async UniTask ShowRoutineAsync(DialogStep step, bool isAuto)
        {
            var dialogDataList = dialogDataListByStep.FirstOrDefault(data => data.step == step).dialogDataList;
            if (dialogDataList == null) return;
            if (_dialogObject != null) _dialogObject.SetActive(true);
            isDialogActive = true;
            currentIndex = 0;

            while (isDialogActive && currentIndex < dialogDataList.Count)
            {
                var data = dialogDataList[currentIndex];
                if (data == null)
                {
                    currentIndex++;
                    continue;
                }

                // Nameも表示
                SetNameText(data.Name);

                await ShowTextByCharAsync(data.Description);
                if (isAuto)
                {
                    await UniTask.Delay(AutoHideMilliseconds, ignoreTimeScale: true);
                }
                else if (_waitConfirm != null)
                {
                    await _waitConfirm();
                }

                currentIndex++;
            }
            if (_dialogObject != null) _dialogObject.SetActive(false);
            isDialogActive = false;
        }

        private void SetNameText(object nameObj)
        {
            if (_nameText == null)
                return;
            if (nameObj == null)
            {
                _nameText.text = "";
            }
            else
            {
                _nameText.text = nameObj.ToString();
            }
        }

        /// <summary>
        /// テキストを1文字ずつ表示
        /// </summary>
        private async UniTask ShowTextByCharAsync(string fullText)
        {
            if (_dialogText == null)
                return;
            _dialogText.text = "";
            Vector3 position = _dialogObject != null ? _dialogObject.transform.position : transform.position;
            CancellationTokenSource typingCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            PlayTypingSeAsync(position, typingCts.Token).Forget();

            try
            {
                foreach (char c in fullText)
                {
                    _dialogText.text += c;
                    await UniTask.Delay((int)(charInterval * 1000), ignoreTimeScale: true, cancellationToken: typingCts.Token);
                }
            }
            finally
            {
                typingCts.Cancel();
                typingCts.Dispose();
            }
        }

        async UniTaskVoid PlayTypingSeAsync(Vector3 position, CancellationToken token)
        {
            int typingIndex = 0;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.PlaySE(SEType.Typing, position, out typingIndex);
                    }

                    await UniTask.Delay(System.TimeSpan.FromSeconds(0.1f), cancellationToken: token);

                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.StopSE(typingIndex, SEType.Typing);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.StopSE(typingIndex, SEType.Typing);
                }
            }
        }

        /// <summary>
        /// 外部からダイアログUIを強制終了したい時
        /// </summary>
        public void ClearTexts()
        {
            if (_dialogText != null)
            {
                _dialogText.text = "";
            }

            if (_nameText != null)
            {
                _nameText.text = "";
            }
        }

        public void Hide()
        {
            isDialogActive = false;
            if (_dialogObject != null) _dialogObject.SetActive(false);
            ClearTexts();
        }
    }
}


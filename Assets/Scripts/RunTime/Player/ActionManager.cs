using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using WrightFliyer.OutoGame;

/// <summary>
/// 特定イベント時にXR移動を禁止・解除するためのマネージャ
/// </summary>
public class ActionManager : MonoBehaviour
{

    public static ActionManager instance {  get; private set; }
    [Header("XR Move Providerの参照 (XR Origin配下にアタッチされていること)")]
    [SerializeField]
    private ContinuousMoveProvider moveProvider;

    [Header("XR Move 用 InputActionReference (Moveアクション)")]
    [Tooltip("XR OriginやPlayerにアタッチされているMove操作InputActionReference")]
    [SerializeField]
    private List<InputActionReference> moveActionReferences;
    [SerializeField]
    private string[] MoveRefActionNames = { "XRI Right Locomotion", "XRI Left Locomotion" } ;
    const string actionName = "Move";
    // 状態を保持（初期状態：移動可）
    private bool isMovementLocked = false;
    [SerializeField] InputActionAsset inputActions;


    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }

        if (!isMovementLocked)
        {
            return;
        }

        // Move の InputAction はシーンではなくアセット側にある。
        // シーンと一緒にこのコンポーネントが消えても Disable が残るので、ここで戻す。
        for (int i = 0; i < moveActionReferences.Count; i++)
        {
            var reference = moveActionReferences[i];
            if (reference != null && reference.action != null)
            {
                reference.action.Enable();
            }
        }
    }
    //後で消してね
    private void Update()
    {
        if (Keyboard.current.insertKey.wasPressedThisFrame)
        {
            if (!isMovementLocked) LockMovement();
            else UnlockMovement();
        }
    }
    /// <summary>
    /// 移動禁止状態に遷移
    /// （スクリプトからイベント処理などで呼び出す）
    /// </summary>
    public void LockMovement()
    {
        if (isMovementLocked) return;
        isMovementLocked = true;
        Debug.Log("ロックしました");

        // XR Interaction Toolkit の Continuous Move Provider 移動を無効化する
        if (moveProvider != null)
        {
            moveProvider.enabled = false;
        }

        for (int i = 0; i < moveActionReferences.Count; i++)
        {
            var reference = moveActionReferences[i];
            if (reference != null && reference.action != null)
            {
                reference.action.Disable();
            }
        }
        // InputActionもdisableしてスティック入力も受け付けない
        
    }

    /// <summary>
    /// 移動禁止解除（再び移動可にする）
    /// </summary>
    public void UnlockMovement()
    {
        if (!isMovementLocked) return;
        isMovementLocked = false;
        Debug.Log("anロックしました");

        // Move Providerを再度有効化
        if (moveProvider != null)
        {
            moveProvider.enabled = true;
        }

        // スティック入力アクションも再有効化
        for (int i = 0; i < moveActionReferences.Count; i++)
        {
            var reference = moveActionReferences[i];
            if (reference != null && reference.action != null)
            {
                reference.action.Enable();
            }
        }
    }

    private void Reset()
    {
        // XR Origin配下にあるContinuousMoveProviderを自動参照
        if (moveProvider == null)
        {
            moveProvider = FindFirstObjectByType<ContinuousMoveProvider>();
        }

        if (moveActionReferences.Count != 0 && !moveActionReferences.Contains(null)) return;
        for (int i = 0; i < MoveRefActionNames.Length; i++)
        {
            var targetName = MoveRefActionNames[i];
            var map = inputActions.FindActionMap(targetName);
            moveActionReferences.Add(InputActionReference.Create(map.FindAction(actionName)));
        }
  
        // Move用のInputActionReference探す（"Move" という名前前提）

    }
}
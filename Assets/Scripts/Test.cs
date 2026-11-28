using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;
using UnityEngine.InputSystem;
public class Test : MonoBehaviour
{
    [SerializeField] bool _isTestDialog = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_isTestDialog) return;
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            _isTestDialog = true;
            DialogManager.instance.ShowDialog(DialogStep.Step1).Forget();
         }
    }
}

using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;

[Serializable]
public class SpecificCountShow
{
    [SerializeField] int _countStep1 = 50;
    [SerializeField] int _countStep2 = 100;
    [SerializeField] int _countStep3 = 150;

    public async UniTask ShowSpecificLog(int count)
    {
        switch (count)
        {
            case var _ when count == _countStep1:
                await Show(DialogStep.Step1);
                break;
            case var _ when count == _countStep2:
                await Show(DialogStep.Step2);
                break;
            case var _ when count == _countStep3:
                await Show(DialogStep.Step3);
                break;
        }
    }

    async UniTask Show(DialogStep step)
    {
        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[SpecificCountShow] DialogManagerが見つかりません。");
            return;
        }

        await DialogManager.instance.ShowDialog(step, true);
    }
}

using System.Collections.Generic;
using UnityEngine;
using WrightFliyer.OutoGame.Dialog;


public enum DialogStep
{
    Step1 = 1,
    Step2 = 2,
    Step3 = 3,
    Step4 = 4,
    Step5 = 5,
}

[CreateAssetMenu(fileName = "SceneDialogDataByStep", menuName = "Scriptable Objects/SceneDialogDataByStep")]

public class SceneDialogDataByStep : ScriptableObject
{
     [field: SerializeField] public List<DialogData> dialogDataList;
    [field: SerializeField] public DialogStep step;
}

using UnityEngine;

namespace WrightFliyer.OutoGame.Dialog
{
    public enum Name
    {
        Player,
        Wilbur,
        Orville
    }

    [CreateAssetMenu(fileName = "DialogData", menuName = "Scriptable Objects/DialogData")]
    public class DialogData : ScriptableObject
    {
        [field: SerializeField] public Name Name;
        [TextArea(0, 3)]
        [field: SerializeField] public string Description;
        [field: SerializeField] public int Index;
    }
}


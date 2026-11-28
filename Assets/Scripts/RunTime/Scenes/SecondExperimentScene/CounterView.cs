using TMPro;
using UnityEngine;

public class CounterView : ViewBase
{
    [SerializeField] TMP_Text _countText;

    public void Show(int count)
    {
        if (_countText == null)
        {
            return;
        }

        _countText.text = count.ToString();
    }
}

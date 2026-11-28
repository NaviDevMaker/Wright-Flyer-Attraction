using UnityEngine;
using System.Linq;
public class StartSceneBrotherManager : MonoBehaviour
{
    [SerializeField]
    private BrotherController[] startBrothers = new BrotherController[2];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 2つのBrotherControllerをシリアライズフィールドで保持
    }

    // それぞれのBrotherControllerのStartMove()を呼ぶ
    public void StartBroterMove()
    {
        foreach (var brother in startBrothers)
        {
            if (brother != null)
            {
                brother.StartMove();
            }
            else
            {
                Debug.LogWarning("[StartSceneBrotherManager] startBrothers 配列にnullがあります。");
            }
        }
    }

    public bool IsConversationState()
        => startBrothers.Count(brother => brother._currentState is ConversationState) == startBrothers.Length;
    // Update is called once per frame
    void Update()
    {
        
    }
    void Initialize()
    {
    }
}

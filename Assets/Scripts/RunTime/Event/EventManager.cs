using UnityEngine;
using WrightFliyer.OutoGame; // SingletonMonoBehaviourのnamespace
using System.Linq;

public class EventManager : SingletonMonoBehaviour<EventManager>
{
    /// <summary>
    /// シーン内のEventBaseとIEventTriggerを見つけて関連付けを初期化します。
    /// </summary>
    public void Initialize()
    {
        // シーン上の全てのEventBaseを取得
        var eventBases = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<EventBase>().ToList();
        
        // シーン上の全てのIEventTriggerを取得
        var eventTriggers = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<EventTriggerBase>().ToList();

        // それぞれのEventTriggerにEventBaseのイベントをInitializeで設定する
        // シンプルに数を合わせて順番に対応付け（拡張する場合は対応付けロジックを工夫する）
        int count = Mathf.Min(eventBases.Count, eventTriggers.Count);
        for (int i = 0; i < count; i++)
        {
            eventTriggers[i].Initialize(eventBases[i].GetEvent());
            eventBases[i].Initialize(eventTriggers[i]);
        }
    }

   
    private void Start()
    {
        Initialize();
    }
}
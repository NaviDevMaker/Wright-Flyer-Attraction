using UnityEngine;
using UnityEngine.SceneManagement;
using WrightFliyer.OutoGame; // SingletonMonoBehaviourのnamespace
using System.Linq;

public class EventManager : SingletonMonoBehaviour<EventManager>
{
    /// <summary>
    /// シーン内のEventBaseとIEventTriggerを見つけて関連付けを初期化します。
    /// </summary>
    public void Initialize()
    {
        Initialize(SceneManager.GetActiveScene());
    }

    public void Initialize(Scene scene)
    {
        var eventBases = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<EventBase>()
            .Where(eventBase => eventBase.gameObject.scene == scene)
            .ToList();

        var eventTriggers = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<EventTriggerBase>()
            .Where(trigger => trigger.gameObject.scene == scene)
            .ToList();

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
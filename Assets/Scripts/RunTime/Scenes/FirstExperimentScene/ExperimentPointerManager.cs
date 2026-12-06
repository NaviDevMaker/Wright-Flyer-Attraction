using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame.Dialog;
using System;
using System.Linq;

[Serializable]
public class ExperimentPointerData
{
    [field: SerializeField]
    public FirstExperimentPointer Pointer { get; private set; }

    [field: SerializeField]
    public GameObject targetObj { get; private set; }

    [field: SerializeField]
    public List<GameObject> hideObjects { get; private set; } = new();
}

public class ExperimentPointerManager : MonoBehaviour
{
    [SerializeField] List<ExperimentPointerData> _pointers;
    readonly ObjectChanger _objectChanger = new();

    private void Awake()
    {
        Initialize();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Initialize()
    {
        _pointers.ForEach(data =>
        {
            data.Pointer.Intialize(ExecuteResult);
            _objectChanger.Switch(data.targetObj, data.Pointer.gameObject, false);
        });
    }

    void ExecuteResult(FirstExperimentPointer pointer)
    {
        ChangeTarget(pointer,isNew:true);
        StartEvent();
        switch (pointer._type)
        {
            case FirstExperimentType.Elevater:
                ElevaterEventAsync(pointer).Forget();
                break;
            case FirstExperimentType.Curve:
                CurveEventAsync().Forget();
                break;
            case FirstExperimentType.Area:
                AreaEventAsync().Forget();
                break;
            default:
                break;
        }
    }

    async UniTask ElevaterEventAsync(FirstExperimentPointer pointer)
    {
        try
        {
            if (DialogManager.instance == null)
            {
                Debug.Log("The dialogManager is NULL!!");
                return;
            }

            await DialogManager.instance.ShowDialog(DialogStep.Step1);
            ChangeTarget(pointer);
            var wait = 1.0f;
            await UniTask.Delay(TimeSpan.FromSeconds(wait),cancellationToken:destroyCancellationToken);
        }
        finally
        {
            EndEvent();
        }
    }

    async UniTask CurveEventAsync()
    {
        try
        {
            if (DialogManager.instance == null)
            {
                Debug.Log("The dialogManager is NULL!!");
                return;
            }

            await DialogManager.instance.ShowDialog(DialogStep.Step2);

            if (SceneTransitioner.instance == null)
            {
                Debug.LogWarning("[ExperimentPointerManager] SceneTransitionerが見つかりません。");
                return;
            }

            await SceneTransitioner.instance.TransitionAsync(SceneNames.CrashScene);
        }
        finally
        {
            if (this != null)
            {
                EndEvent();
            }
        }
    }

    async UniTask AreaEventAsync()
    {
        try
        {
            if (DialogManager.instance == null)
            {
                Debug.Log("The dialogManager is NULL!!");
                return;
            }

            await DialogManager.instance.ShowDialog(DialogStep.Step3);

            if (SceneTransitioner.instance == null)
            {
                Debug.LogWarning("[ExperimentPointerManager] SceneTransitionerが見つかりません。");
                return;
            }

            await SceneTransitioner.instance.TransitionAsync(SceneNames.SucessScene1);
        }
        finally
        {
            if (this != null)
            {
                EndEvent();
            }
        }
    }

    void ChangeTarget(FirstExperimentPointer pointer,bool isNew = default)
    {
        var data = _pointers.FirstOrDefault(entry => entry.Pointer == pointer);
        if (data == null)
        {
            return;
        }

        GameObject[] listed = CollectHideObjects(data);
        if (isNew)
        {
            _objectChanger.Switch(WithPointer(listed, pointer.gameObject), false, data.targetObj);
            return;
        }

        _objectChanger.Switch(new[] { data.targetObj }, false, WithPointer(listed, pointer.gameObject));
    }

    static GameObject[] CollectHideObjects(ExperimentPointerData data)
    {
        List<GameObject> list = data.hideObjects;
        if (list == null || list.Count == 0)
        {
            return Array.Empty<GameObject>();
        }

        return list.ToArray();
    }

    static GameObject[] WithPointer(GameObject[] listed, GameObject pointerObject)
    {
        int count = listed == null ? 0 : listed.Length;
        if (pointerObject == null)
        {
            return listed ?? Array.Empty<GameObject>();
        }

        bool includePointer = count == 0 || Array.IndexOf(listed, pointerObject) < 0;
        int length = includePointer ? count + 1 : count;
        var result = new GameObject[length];
        result[0] = pointerObject;
        int index = 1;
        for (int i = 0; i < count; i++)
        {
            if (listed[i] == pointerObject)
            {
                continue;
            }

            result[index] = listed[i];
            index++;
        }

        return result;
    }
    void StartEvent()
    {
        _pointers.ForEach(data => data.Pointer.StartEvent());
    }

    void EndEvent()
    {
        _pointers.ForEach(data => data.Pointer.EndEventAction());
    }
}

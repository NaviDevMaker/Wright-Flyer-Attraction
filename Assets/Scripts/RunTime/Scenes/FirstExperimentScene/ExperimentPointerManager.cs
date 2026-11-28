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
            _objectChanger.Switch(data.targetObj, data.Pointer.gameObject);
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

        var current = isNew ? pointer.gameObject : data.targetObj;
        var newObj = isNew ? data.targetObj : pointer.gameObject;
         _objectChanger.Switch(current,newObj);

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

using Cysharp.Threading.Tasks;
using UnityEngine;
using WrightFliyer.InGame.LastNight;
using WrightFliyer.OutoGame.Dialog;

public class LastNightEventManager : MonoBehaviour
{
    [SerializeField] LastNightBrotherMannager _brotherMannager;
    [SerializeField] SampleGrider _sampleGrider;
    [SerializeField] DirectionalLightBehaviour _directionalLight;

    public LastNightBrotherMannager BrotherMannager => _brotherMannager;
    public SampleGrider SampleGrider => _sampleGrider;

    public async UniTask StartLastSceneEvent()
    {
        if (_brotherMannager == null)
        {
            Debug.LogWarning("[LastNightEventManager] LastNightBrotherMannagerがアサインされていません。", this);
            return;
        }

        await ExecuteBehave();

        if (SceneTransitioner.instance == null)
        {
            Debug.LogWarning("[LastNightEventManager] SceneTransitionerが見つかりません。", this);
            return;
        }

        await SceneTransitioner.instance.TransitionAsync(SceneNames.LastFlightScene);
    }

    public async UniTask ExecuteBehave()
    {
        if (_brotherMannager == null)
        {
            Debug.LogWarning("[LastNightEventManager] LastNightBrotherMannagerがアサインされていません。", this);
            return;
        }

        if (DialogManager.instance == null)
        {
            Debug.LogWarning("[LastNightEventManager] DialogManagerが見つかりません。", this);
            return;
        }

        int count = DialogManager.instance.GetDialogStepCount();
        for (int i = 1; i <= count; i++)
        {
            var current = (DialogStep)i;
            await _brotherMannager.ChangeBehaviour(current);
            await DialogManager.instance.ShowDialog(current);
            await StartBuildAction(i);
        }
    }

    public async UniTask StartBuildAction(int step)
    {
        switch (step)
        {
            case 3:
                await UniTask.WhenAll(BuildSampleGriderAsync(), RaiseDirectionalLightAsync());
                break;
            default:
                await UniTask.CompletedTask;
                break;
        }
    }

    async UniTask BuildSampleGriderAsync()
    {
        if (_sampleGrider == null)
        {
            Debug.LogWarning("[LastNightEventManager] SampleGriderがアサインされていません。", this);
            return;
        }

        await _sampleGrider.StartBuildAction();
    }

    async UniTask RaiseDirectionalLightAsync()
    {
        if (_directionalLight == null)
        {
            _directionalLight = FindAnyObjectByType<DirectionalLightBehaviour>();
        }

        if (_directionalLight == null)
        {
            Debug.LogWarning("[LastNightEventManager] DirectionalLightBehaviourが見つかりません。", this);
            return;
        }

        await _directionalLight.RaiseIntensityAsync(destroyCancellationToken);
    }
}

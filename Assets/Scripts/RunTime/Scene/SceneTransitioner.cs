using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame;
using UnityEngine.InputSystem;

/// <summary>
/// シーン遷移管理クラス。フェードイン/アウトしながら安全にシーン遷移する
/// </summary>
public enum SceneNames
{ 
    StartScene,
    FirstFlyScene,
    FirstExperimentScene,
    CrashScene,
    SucessScene1,
    SecondExperimentScene,
    LastNightScene,
    LastFlightScene
}

public class SceneTransitioner : SingletonMonoBehaviour<SceneTransitioner>
{
    /// <summary>
    /// シーン遷移を行う。フェードイン後にシーンロード・完了後フェードアウト
    /// </summary>
    /// <param name="sceneName">遷移先シーン名</param>
    /// <param name="fadeDuration">フェード時間(秒)</param>
    /// 
    private void Update()
    {
        if (Keyboard.current.shiftKey.wasPressedThisFrame) TransitionAsync(SceneNames.StartScene).Forget();

    }
    public async UniTask TransitionAsync(SceneNames sceneName)
    {
        // フェードアウト（画面暗くする）
        await Fade.instance.FadeOutAsync();

        // シーンの非同期ロード開始（Singleモード）
        var loadOp = SceneManager.LoadSceneAsync(sceneName.ToString(), LoadSceneMode.Single);
        loadOp.allowSceneActivation = false;

        // シーンロード進捗を監視（90%で止まるUnity仕様に注意）
        while (loadOp.progress < 0.9f)
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
        }

        // アクティベーションOK
        loadOp.allowSceneActivation = true;

        // 完全にロードされるまで待つ
        while (!loadOp.isDone)
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
        }

        // フェードイン（画面明るくする）
        await Fade.instance.FadeInAsync();
    }
}
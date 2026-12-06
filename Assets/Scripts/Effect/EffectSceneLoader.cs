using UnityEngine;
using UnityEngine.SceneManagement;

public static class EffectSceneLoader
{
    public const string SceneName = "EffectScene";

    static bool _loading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureLoaded();
    }

    public static bool IsEffectScene(Scene scene)
    {
        return scene.name == SceneName;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsEffectScene(scene))
        {
            return;
        }

        EnsureLoaded();
    }

    static void EnsureLoaded()
    {
        if (EffectManager.instance != null || _loading)
        {
            return;
        }

        Scene scene = SceneManager.GetSceneByName(SceneName);
        if (scene.IsValid() && scene.isLoaded)
        {
            return;
        }

        _loading = true;
        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Additive);
        if (operation == null)
        {
            _loading = false;
            Debug.LogWarning($"[EffectSceneLoader] {SceneName} をAdditiveで読めません。ビルド設定に入っているか確認してください。");
            return;
        }

        operation.completed += _ => _loading = false;
    }
}

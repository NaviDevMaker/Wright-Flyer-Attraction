using UnityEngine;
using UnityEngine.SceneManagement;

public static class AudioSceneLoader
{
    public const string SceneName = "AudioScene";

    static bool _loading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureLoaded();
    }

    public static bool IsAudioScene(Scene scene)
    {
        return scene.name == SceneName;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsAudioScene(scene))
        {
            return;
        }

        EnsureLoaded();
    }

    static void EnsureLoaded()
    {
        if (AudioManager.instance != null || _loading)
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
            Debug.LogWarning($"[AudioSceneLoader] {SceneName} をAdditiveで読めません。ビルド設定に入っているか確認してください。");
            return;
        }

        operation.completed += _ => _loading = false;
    }
}

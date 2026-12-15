using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using WrightFliyer.OutoGame;

/// <summary>
/// シングルトン・フェード管理クラス。UniTaskでフェードイン・フェードアウトを提供
/// </summary>
public class Fade : SingletonMonoBehaviour<Fade>
{
    [Header("フェードカラー (たとえば黒など)")]
    [SerializeField]
    private Color fadeColor = Color.black;

    [Header("フェードに使うCanvasGroup (必須)")]
    [SerializeField]
    private CanvasGroup fadeCanvasGroup;

    [Header("フェードに使うImage (オプション)")]
    [SerializeField]
    private UnityEngine.UI.Image fadeImage;

    [Header("フェードを映すカメラ。シーンロード時にSceneSetuperが設定する")]
    [SerializeField]
    private Camera fadeCamera;

    [Header("カメラからの距離")]
    [SerializeField]
    private float planeDistance = 1f;

    [Header("デフォルトのフェード時間 (秒)")]
    [SerializeField]
    private float defaultDuration = 1.0f;

    private bool isFading = false;

    protected override void Awake()
    {
        base.Awake();
        if (instance != this)
        {
            return;
        }

        if (fadeCanvasGroup == null)
        {
            var fadeObj = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            var canvas = fadeObj.GetComponent<Canvas>();
            fadeCanvasGroup = fadeObj.GetComponent<CanvasGroup>();
            fadeImage = fadeObj.GetComponent<UnityEngine.UI.Image>();

            ApplyCameraSpace(canvas);
            fadeImage.color = fadeColor;
            fadeObj.transform.SetParent(transform, false);
            StretchToScreen(fadeImage.rectTransform);
        }
        else
        {
            fadeCanvasGroup.transform.SetParent(transform, true);
            var canvas = fadeCanvasGroup.GetComponent<Canvas>();
            if (canvas != null)
            {
                ApplyCameraSpace(canvas);
            }
            if (fadeImage != null)
            {
                fadeImage.color = fadeColor;
                StretchToScreen(fadeImage.rectTransform);
            }
        }

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0.0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }
    }

    /// <summary>
    /// フェードアウト（画面を暗くする）UniTask版。色を省略したときは黒。
    /// </summary>
    public async UniTask FadeOutAsync(float duration = -1f, Color color = default)
    {
        if (isFading) return;
        isFading = true;
        if (duration < 0)
            duration = defaultDuration;

        if (color == Color.white)
        { 
            var canvas = fadeCanvasGroup.GetComponent<Canvas>();
            var lastSceneDis = 0.3f;
            canvas.planeDistance = lastSceneDis;
        }
        ApplyFadeColor(color);
        if (fadeCanvasGroup != null)
            fadeCanvasGroup.blocksRaycasts = true;
        EnsureCamera();
        await FadeRoutineAsync(0f, 1f, duration);
        isFading = false;
    }

    /// <summary>
    /// フェードイン（画面を明るくする）UniTask版
    /// </summary>
    public async UniTask FadeInAsync(float duration = -1f)
    {
        if (isFading) return;
        isFading = true;
        if (duration < 0)
            duration = defaultDuration;

        if (fadeCanvasGroup != null)
            fadeCanvasGroup.blocksRaycasts = true;
        EnsureCamera();
        await FadeRoutineAsync(1f, 0f, duration);
        isFading = false;
    }

    /// <summary>
    /// コアとなるフェード補間メソッド (UniTask利用)
    /// </summary>
    private async UniTask FadeRoutineAsync(float from, float to, float duration)
    {
        if (fadeCanvasGroup == null) return;

        fadeCanvasGroup.alpha = from;
        if (duration <= 0f)
        {
            fadeCanvasGroup.alpha = to;
            if (to == 0f)
                fadeCanvasGroup.blocksRaycasts = false;
            return;
        }

        // シーンロード直後の巨大な unscaledDeltaTime を捨ててから計測する
        await UniTask.Yield(PlayerLoopTiming.Update);

        float startTime = Time.unscaledTime;
        while (true)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - startTime) / duration);
            fadeCanvasGroup.alpha = Mathf.Lerp(from, to, t);
            if (t >= 1f)
            {
                break;
            }

            await UniTask.Yield(PlayerLoopTiming.Update);
        }

        fadeCanvasGroup.alpha = to;

        if (to == 0f)
            fadeCanvasGroup.blocksRaycasts = false;
    }

    void ApplyFadeColor(Color color)
    {
        if (color == default)
        {
            color = Color.black;
        }

        color.a = 1f;
        fadeColor = color;
        if (fadeImage == null && fadeCanvasGroup != null)
        {
            fadeImage = fadeCanvasGroup.GetComponent<UnityEngine.UI.Image>();
        }

        if (fadeImage != null)
        {
            fadeImage.color = color;
        }
    }

    void ApplyCameraSpace(Canvas canvas)
    {
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = ResolveCamera();
        canvas.planeDistance = Mathf.Max(planeDistance, 0.01f);
        canvas.sortingOrder = 1000;
        if (canvas.worldCamera == null)
        {
            Debug.LogWarning("[Fade] フェード用カメラが見つかりません。");
        }
    }

    void EnsureCamera()
    {
        if (fadeCanvasGroup == null)
        {
            return;
        }

        var canvas = fadeCanvasGroup.GetComponent<Canvas>();
        if (canvas == null)
        {
            return;
        }

        if (canvas.worldCamera == null)
        {
            ApplyCameraSpace(canvas);
        }
    }

    public void SetCamera(Camera camera)
    {
        fadeCamera = camera;
        if (fadeCanvasGroup == null)
        {
            return;
        }

        var canvas = fadeCanvasGroup.GetComponent<Canvas>();
        if (canvas != null)
        {
            ApplyCameraSpace(canvas);
        }
    }

    Camera ResolveCamera()
    {
        return fadeCamera;
    }

    static void StretchToScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
        rect.localPosition = Vector3.zero;
    }

    /// <summary>
    /// 現在フェードで非表示ならtrue
    /// </summary>
    public bool IsFaded => fadeCanvasGroup != null && fadeCanvasGroup.alpha > 0.99f;

    /// <summary>
    /// alphaを任意で設定可能
    /// </summary>
    public void SetAlpha(float alpha)
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = Mathf.Clamp01(alpha);
            fadeCanvasGroup.blocksRaycasts = alpha > 0f;
        }
    }
}
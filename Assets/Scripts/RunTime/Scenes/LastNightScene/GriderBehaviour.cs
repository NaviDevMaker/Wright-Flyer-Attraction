using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class GriderBehaviour
{
    [SerializeField, Min(0f)] float _appearDuration = 1f;

    List<RendererState> _states = new();

    public void Hide(GameObject target, GameObject owner)
    {
        if (target == null)
        {
            Debug.LogWarning("[GriderBehaviour] targetObjがありません。");
            return;
        }

        CacheStates(target);
        for (int i = 0; i < _states.Count; i++)
        {
            RendererState state = _states[i];
            SetTransparent(state.Material);
            ApplyAlpha(state.Material, state.Color, 0f);
        }

        if (target != owner)
        {
            target.SetActive(false);
        }
    }

    public async UniTask AppearAsync(GameObject target, GameObject owner, CancellationToken token)
    {
        if (target == null)
        {
            Debug.LogWarning("[GriderBehaviour] targetObjがありません。");
            return;
        }

        if (_states == null || _states.Count == 0)
        {
            CacheStates(target);
        }

        if (target != owner)
        {
            target.SetActive(true);
        }

        float duration = Mathf.Max(_appearDuration, 0f);
        if (duration <= 0f)
        {
            ShowFully();
            return;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            ApplyAppearAlpha(alpha);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        ShowFully();
    }

    void CacheStates(GameObject target)
    {
        if (_states == null)
        {
            _states = new List<RendererState>();
        }

        _states.Clear();
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null)
            {
                continue;
            }

            Material material = renderer.material;
            Color color = material.HasProperty("_BaseColor") ? material.GetColor("_BaseColor") : material.color;
            _states.Add(new RendererState(material, color));
        }

        if (_states.Count == 0)
        {
            Debug.LogWarning("[GriderBehaviour] 透明にするRendererが見つかりません。", target);
        }
    }

    void ApplyAppearAlpha(float normalizedAlpha)
    {
        for (int i = 0; i < _states.Count; i++)
        {
            RendererState state = _states[i];
            if (state.Material == null)
            {
                continue;
            }

            ApplyAlpha(state.Material, state.Color, state.Color.a * normalizedAlpha);
        }
    }

    void ShowFully()
    {
        for (int i = 0; i < _states.Count; i++)
        {
            RendererState state = _states[i];
            if (state.Material == null)
            {
                continue;
            }

            ApplyAlpha(state.Material, state.Color, state.Color.a);
            RestoreSurface(state);
        }
    }

    static void SetTransparent(Material material)
    {
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", 1f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_SURFACE_TYPE_OPAQUE");
        }
        else
        {
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }

        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.renderQueue = (int)RenderQueue.Transparent;
    }

    static void RestoreSurface(RendererState state)
    {
        Material material = state.Material;
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", state.Surface);
            if (state.Surface < 0.5f)
            {
                material.SetOverrideTag("RenderType", "Opaque");
                material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.EnableKeyword("_SURFACE_TYPE_OPAQUE");
                material.SetInt("_ZWrite", 1);
            }
        }

        material.renderQueue = state.RenderQueue;
    }

    static void ApplyAlpha(Material material, Color color, float alpha)
    {
        color.a = alpha;
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        material.color = color;
    }

    readonly struct RendererState
    {
        public Material Material { get; }
        public Color Color { get; }
        public float Surface { get; }
        public int RenderQueue { get; }

        public RendererState(Material material, Color color)
        {
            Material = material;
            Color = color;
            Surface = material.HasProperty("_Surface") ? material.GetFloat("_Surface") : 0f;
            RenderQueue = material.renderQueue;
        }
    }
}

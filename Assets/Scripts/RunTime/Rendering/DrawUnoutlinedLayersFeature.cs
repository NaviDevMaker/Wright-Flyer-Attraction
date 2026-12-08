using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class DrawUnoutlinedLayersFeature : ScriptableRendererFeature
{
    [SerializeField] LayerMask _layers = (1 << 0) | (1 << 6) | (1 << 7);

    DrawUnoutlinedLayersPass _pass;

    public override void Create()
    {
        _pass = new DrawUnoutlinedLayersPass();
        _pass.renderPassEvent = (RenderPassEvent)((int)RenderPassEvent.BeforeRenderingTransparents + 1);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (_pass == null || _layers == 0)
        {
            return;
        }

        if (renderingData.cameraData.cameraType == CameraType.Preview)
        {
            return;
        }

        _pass.Setup(_layers);
        renderer.EnqueuePass(_pass);
    }

    class DrawUnoutlinedLayersPass : ScriptableRenderPass
    {
        LayerMask _layers;

        class PassData
        {
            public RendererListHandle rendererList;
        }

        public DrawUnoutlinedLayersPass()
        {
            profilingSampler = new ProfilingSampler("Draw Unoutlined Layers");
        }

        public void Setup(LayerMask layers)
        {
            _layers = layers;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            UniversalLightData lightData = frameData.Get<UniversalLightData>();

            if (!resourceData.activeColorTexture.IsValid() || !resourceData.activeDepthTexture.IsValid())
            {
                return;
            }

            using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out PassData passData, profilingSampler))
            {
                builder.UseAllGlobalTextures(true);
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.ReadWrite);

                if (resourceData.mainShadowsTexture.IsValid())
                {
                    builder.UseTexture(resourceData.mainShadowsTexture, AccessFlags.Read);
                }

                if (resourceData.additionalShadowsTexture.IsValid())
                {
                    builder.UseTexture(resourceData.additionalShadowsTexture, AccessFlags.Read);
                }

                var shaderTags = new List<ShaderTagId>
                {
                    new ShaderTagId("UniversalForward"),
                    new ShaderTagId("UniversalForwardOnly"),
                    new ShaderTagId("LightweightForward"),
                    new ShaderTagId("SRPDefaultUnlit"),
                };
                DrawingSettings drawSettings = RenderingUtils.CreateDrawingSettings(shaderTags, renderingData, cameraData, lightData, cameraData.defaultOpaqueSortFlags);
                FilteringSettings filterSettings = new FilteringSettings(RenderQueueRange.opaque, _layers);
                RendererListParams rendererListParams = new RendererListParams(renderingData.cullResults, drawSettings, filterSettings);
                passData.rendererList = renderGraph.CreateRendererList(rendererListParams);
                builder.UseRendererList(passData.rendererList);
                builder.AllowGlobalStateModification(true);

                if (cameraData.xr.enabled)
                {
                    builder.EnableFoveatedRasterization(cameraData.xr.supportsFoveatedRendering);
                    builder.SetExtendedFeatureFlags(ExtendedFeatureFlags.MultiviewRenderRegionsCompatible);
                }

                builder.SetRenderFunc((PassData data, RasterGraphContext context) =>
                {
                    context.cmd.DrawRendererList(data.rendererList);
                });
            }
        }
    }
}

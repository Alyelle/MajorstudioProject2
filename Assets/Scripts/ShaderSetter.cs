using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShaderSetter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // public ScriptableRendererFeature fullScreenShader;
    public RenderPipelineAsset renderPipelineAsset;
    // public Material material;
    void Start()
    {
        if (renderPipelineAsset == null) return;
        GraphicsSettings.defaultRenderPipeline = renderPipelineAsset;
        QualitySettings.renderPipeline = renderPipelineAsset;
        // GraphicsSettings.re
        // fullScreenShader.SetActive(true);
    }

    // Update is called once per frame
    // void Update()
    // {
        
    // }
}

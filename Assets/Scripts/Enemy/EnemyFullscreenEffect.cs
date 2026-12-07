using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class EnemyFullscreenEffect : MonoBehaviour {
    public Transform effectCenter;
    public Material rendererMaterial;
    public AnimationCurve distanceStrengthCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));

    private ScriptableRenderer scriptableRenderer;
    private PropertyInfo property;
    private List<ScriptableRendererFeature> features = new();

    void Update() {
        ApplyEffectPosition();
    }

    void OnDisable() {
        rendererMaterial.SetFloat("_Strength", 0f);
    }

    public void ApplyEffectPosition() {
        Camera currentCamera = Application.isPlaying ? Camera.main : Camera.current;

        if (currentCamera == null) return;

        if (scriptableRenderer == null) SetRenderer();

        foreach (ScriptableRendererFeature feature in features) {
            if (feature.name == "Fullscreen Black Hole" && feature.isActive) {
                float distance = Vector3.Distance(currentCamera.transform.position, transform.position);
                float strength = distanceStrengthCurve.Evaluate(distance);

                Vector2 screenPosition = currentCamera.WorldToScreenPoint(effectCenter.position);

                float normalizedX = 1f / Screen.width * screenPosition.x;
                float normalizedY = 1f / Screen.height * screenPosition.y;

                rendererMaterial.SetFloat("_Distance", distance);
                rendererMaterial.SetFloat("_Strength", strength);
                rendererMaterial.SetVector("_Center", new Vector2(normalizedX, normalizedY));
                rendererMaterial.SetVector("_Position", screenPosition);
            }
        }
    }

    private void SetRenderer() {
        scriptableRenderer = (GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset).GetRenderer(0);
        property = typeof(ScriptableRenderer).GetProperty("rendererFeatures", BindingFlags.NonPublic | BindingFlags.Instance);
        features = property.GetValue(scriptableRenderer) as List<ScriptableRendererFeature>;
    }
}

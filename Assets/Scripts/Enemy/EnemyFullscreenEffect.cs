using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class EnemyFullscreenEffect : MonoBehaviour {
    public Transform effectCenter;
    public Collider effectCollider;
    public Material rendererMaterial;
    public AnimationCurve distanceStrengthCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));

    private ScriptableRenderer scriptableRenderer;
    private PropertyInfo property;
    private List<ScriptableRendererFeature> features = new();

    void OnDisable() {
        rendererMaterial.SetFloat("_Strength", 0f);
    }

    void Update() {
        ApplyEffectPosition();
    }

    public void ApplyEffectPosition() {
        Camera currentCamera = Application.isPlaying ? Camera.main : Camera.current;

        if (currentCamera == null) return;

        if (scriptableRenderer == null) SetRenderer();

        foreach (ScriptableRendererFeature feature in features) {
            if (feature.name == "Fullscreen Black Hole" && feature.isActive) {
                float distance = Vector3.Distance(currentCamera.transform.position, transform.position);
                float strength = distanceStrengthCurve.Evaluate(distance);

                // https://discussions.unity.com/t/how-to-get-points-from-a-sphere-that-are-only-visible-in-viewport-screen/914345/4
                // float radius = effectCenter.localScale.x;
                // float obscured = radius * radius / distance;
                // float apparentSize = Mathf.Sqrt(radius * radius - obscured * obscured);

                // https://discussions.unity.com/t/world-size-to-screen-size/724640/4
                Vector3 colliderMin = currentCamera.WorldToScreenPoint(effectCollider.bounds.min);
                Vector3 colliderMax = currentCamera.WorldToScreenPoint(effectCollider.bounds.max);
                colliderMin.x -= currentCamera.pixelRect.x;
                colliderMin.y -= currentCamera.pixelRect.y;
                colliderMax.x -= currentCamera.pixelRect.x;
                colliderMax.y -= currentCamera.pixelRect.y;
                float apparentSize = Mathf.Abs((colliderMax.y - colliderMin.y) / currentCamera.pixelHeight);

                Vector3 screenPosition = currentCamera.WorldToScreenPoint(effectCenter.position);

                float normalizedX = 1f / Screen.width * screenPosition.x;
                float normalizedY = 1f / Screen.height * screenPosition.y;
                Vector2 center = new Vector2(normalizedX, normalizedY);

                rendererMaterial.SetFloat("_Distance", distance);
                rendererMaterial.SetFloat("_Strength", strength);
                rendererMaterial.SetFloat("_Apparent_Size", apparentSize);
                rendererMaterial.SetVector("_Center", center);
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

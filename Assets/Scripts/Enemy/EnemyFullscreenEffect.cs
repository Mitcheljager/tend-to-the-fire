using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class EnemyFullscreenEffect : MonoBehaviour {
    public Transform effectCenter;
    public Collider effectCollider;
    public Renderer effectRenderer;
    public Material rendererMaterial;
    public AnimationCurve distanceStrengthCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));
    [Header("On detect")]
    public float onDetectStrengthMultiplierDurationSeconds = 1f;
    public AnimationCurve onDetectStrengthMultiplierCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));

    private ScriptableRenderer scriptableRenderer;
    private PropertyInfo property;
    private ScriptableRendererFeature scriptableRendererFeature;
    private float currentStrengthMultiplier = 1f;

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

        if (scriptableRendererFeature == null) return;

        float distance = Vector3.Distance(currentCamera.transform.position, effectRenderer.transform.position);
        float strength = distanceStrengthCurve.Evaluate(distance) * currentStrengthMultiplier;

        // https://discussions.unity.com/t/how-to-get-points-from-a-sphere-that-are-only-visible-in-viewport-screen/914345/4
        // float radius = effectCenter.localScale.x;
        // float obscured = radius * radius / distance;
        // float apparentSize = Mathf.Sqrt(radius * radius - obscured * obscured);

        // https://discussions.unity.com/t/world-size-to-screen-size/724640/4
        // Vector3 colliderMin = currentCamera.WorldToScreenPoint(effectCollider.bounds.min) - new Vector3(currentCamera.pixelRect.x, currentCamera.pixelRect.y, 0);
        // Vector3 colliderMax = currentCamera.WorldToScreenPoint(effectCollider.bounds.max) - new Vector3(currentCamera.pixelRect.x, currentCamera.pixelRect.y, 0);
        // float apparentSize = Mathf.Abs((colliderMax.y - colliderMin.y) / Screen.height);

        // float radius = effectRenderer.bounds.extents.x / 2;
        // float l = Mathf.Sqrt(Mathf.Pow(distance, 2) - Mathf.Pow(radius, 2));
        // float t = Mathf.Asin(radius / distance);
        // float h = l * Mathf.Cos(t);
        // float rc = l * Mathf.Sin(t);
        // float apparentSize = rc;

        float top = currentCamera.WorldToScreenPoint(effectCenter.position + new Vector3(0f, effectRenderer.bounds.extents.y, 0f)).y;
        float bottom = currentCamera.WorldToScreenPoint(effectCenter.position - new Vector3(0f, effectRenderer.bounds.extents.y, 0f)).y;
        float relativeSize = (top - bottom) / 2f;
        float apparentSize = 1f / Screen.height * relativeSize;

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

    public void PlayOnDetectCycle() {
        StartCoroutine(OnDetectCycle());
    }

    private void SetRenderer() {
        scriptableRenderer = (GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset).GetRenderer(0);
        PropertyInfo property = typeof(ScriptableRenderer).GetProperty("rendererFeatures", BindingFlags.NonPublic | BindingFlags.Instance);
        List<ScriptableRendererFeature> features = property.GetValue(scriptableRenderer) as List<ScriptableRendererFeature>;

        foreach (ScriptableRendererFeature feature in features) {
            if (feature.name == "Fullscreen Black Hole" && feature.isActive) {
                scriptableRendererFeature = feature;
            }
        }
    }

    private IEnumerator OnDetectCycle() {
        float currentTimeSeconds = 0f;

        while (currentTimeSeconds < onDetectStrengthMultiplierDurationSeconds) {
            float normalizedTime = 1f / onDetectStrengthMultiplierDurationSeconds * currentTimeSeconds;

            currentStrengthMultiplier = onDetectStrengthMultiplierCurve.Evaluate(normalizedTime);

            currentTimeSeconds += Time.deltaTime;

            yield return null;
        }
    }
}

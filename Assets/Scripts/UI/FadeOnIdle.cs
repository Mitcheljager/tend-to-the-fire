using UnityEngine;

public class FadeOnIdle : MonoBehaviour {
    public float idleSeconds = 3f;
    public float fadeTimeSeconds = 2f;
    public UIAnimationHelper uiAnimationHelper;

    private float currentIdleTime = 0f;
    private bool isCurrentlyIdle = false;
    private Controls controls = new Controls();

    void Update() {
        if (controls.keyboard != null && controls.keyboard.anyKey.wasPressedThisFrame || controls.mouse != null && controls.mouse.delta.magnitude > 0.01f || controls.gamepad != null && controls.gamepad.wasUpdatedThisFrame) {
            if (!isCurrentlyIdle) return;

            currentIdleTime = 0f;
            isCurrentlyIdle = false;
            uiAnimationHelper.FadeIn(0f);

            return;
        }

        currentIdleTime += Time.deltaTime;

        if (currentIdleTime < idleSeconds) return;
        if (isCurrentlyIdle) return;

        isCurrentlyIdle = true;
        uiAnimationHelper.FadeOut(fadeTimeSeconds);
    }
}

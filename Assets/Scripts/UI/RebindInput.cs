using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System.Collections;
using TMPro;

public class RebindInput : MonoBehaviour {
    public TMP_Text text;
    public SettingsKey key;
    public string defaultBinding;
    public bool allowMouse = true;

    private bool isAwaitingBinding = false;
    private Controls controls = new Controls();

    void OnDisable() {
        SetBinding(Settings.GetSettingString(key, defaultBinding));
    }

    void Start() {
        SetBinding(Settings.GetSettingString(key, defaultBinding));
    }

    void Update() {
        if (!isAwaitingBinding) return;
        if (controls.keyboard == null) return;

        foreach (KeyControl key in controls.keyboard.allKeys) {
            if ((key == null || !key.wasReleasedThisFrame)) continue;

            SetBinding(key.name);
            break;
        }

        if (!allowMouse) return;

        foreach (ButtonControl control in controls.mouseControls) {
            if ((control == null || !control.wasReleasedThisFrame)) continue;

            SetBinding(control.name);
            break;
        }
    }

    public void AwaitBinding() {
        if (isAwaitingBinding) return;

        text.text = "...";

        StartCoroutine(DelayIsAwaitingBinding());
    }

    public void SetBinding(string binding) {
        Settings.SetSettingString(key, binding);

        text.text = controls.getButtonDisplayOverride(binding);

        isAwaitingBinding = false;

        ChangeEvent.Dispatch(key);
    }

    private IEnumerator DelayIsAwaitingBinding() {
        yield return new WaitForEndOfFrame();

        while(controls.keyboard.anyKey.IsPressed()) {
            yield return new WaitForEndOfFrame();
        }

        isAwaitingBinding = true;
    }
}

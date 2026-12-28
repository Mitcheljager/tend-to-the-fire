using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ControlsSettings : UserSettings {
    public bool isUsingKeyboard = false;

    private PlayerCamera playerCamera;
    private Controls controls = new Controls();

    void OnValidate() {
        ApplyCameraSettings();
        ApplyBindings();
    }

    void Start() {
        ApplyCameraSettings();
        ApplyBindings();
    }

    void Update() {
        bool wasUsingKeyboard = isUsingKeyboard;

        if (controls.keyboard != null && controls.keyboard.anyKey.wasPressedThisFrame) isUsingKeyboard = true;
        if (controls.gamepad != null && controls.gamepad.wasUpdatedThisFrame) isUsingKeyboard = false;

        if (wasUsingKeyboard != isUsingKeyboard) ApplyBindings();
    }

    public override void PossibilyUpdateFromEvent(SettingsKey key) {
        if (key == SettingsKey.MouseSensitivity || key == SettingsKey.ControllerSensitivity || key == SettingsKey.InvertCameraX || key == SettingsKey.InvertCameraY) ApplyCameraSettings();
        if (key.ToString().Contains("Binding")) ApplyBindings();
    }

    public void ApplyCameraSettings() {
        if (playerCamera == null) playerCamera = FindFirstObjectByType<PlayerCamera>();
        if (playerCamera == null) return;

        playerCamera.mouseSensitivity = Mathf.Max(Settings.GetSettingInt(SettingsKey.MouseSensitivity, 25) / 10f, 0.01f);
        playerCamera.controllerSensitivity = Mathf.Max(Settings.GetSettingInt(SettingsKey.ControllerSensitivity, 50) * 2f, 0.01f);
        playerCamera.invertX = Settings.GetSettingsBool(SettingsKey.InvertCameraX);
        playerCamera.invertY = Settings.GetSettingsBool(SettingsKey.InvertCameraY);
    }

    public void RemoveBindings() {
        InputSystem.actions.RemoveAllBindingOverrides();
    }

    public void ApplyBindings() {
        RemoveBindings();

        if (!isUsingKeyboard) return;

        InputAction moveInput = InputSystem.actions.FindAction("Move");

        OverrideMoveComponent(moveInput, "Up",    Settings.GetSettingString(SettingsKey.BindingUp,    "w"));
        OverrideMoveComponent(moveInput, "Down",  Settings.GetSettingString(SettingsKey.BindingDown,  "s"));
        OverrideMoveComponent(moveInput, "Left",  Settings.GetSettingString(SettingsKey.BindingLeft,  "a"));
        OverrideMoveComponent(moveInput, "Right", Settings.GetSettingString(SettingsKey.BindingRight, "d"));

        if (Settings.GetSettingString(SettingsKey.BindingInteract) != "") ApplyAction("Interact", SettingsKey.BindingInteract);
        if (Settings.GetSettingString(SettingsKey.BindingFocus) != "")    ApplyAction("Sprint",   SettingsKey.BindingSprint);
        if (Settings.GetSettingString(SettingsKey.BindingFocus) != "")    ApplyAction("Focus",    SettingsKey.BindingFocus);
        if (Settings.GetSettingString(SettingsKey.BindingDrop) != "")     ApplyAction("Drop",     SettingsKey.BindingDrop);
    }

    private void OverrideMoveComponent(InputAction input, string name, string key) {
        for (int i = 0; i < input.bindings.Count; i++) {
            InputBinding binding = input.bindings[i];

            if (binding.isPartOfComposite && binding.name.ToLower() == name.ToLower()) {
                input.ApplyBindingOverride(i, "<Keyboard>/" + key);
                break;
            }
        }
    }

    private void ApplyAction(string action, SettingsKey settingsKey) {
        string settingsValue = Settings.GetSettingString(settingsKey);

        InputSystem.actions.FindAction(action).ApplyBindingOverride("<Keyboard>/" + Settings.GetSettingString(settingsKey));

        foreach (ButtonControl control in new Controls().mouseControls) {
            if (control.name == settingsValue) {
                InputSystem.actions.FindAction(action).ApplyBindingOverride("<Mouse>/" + Settings.GetSettingString(settingsKey));
            }
        }
    }
}

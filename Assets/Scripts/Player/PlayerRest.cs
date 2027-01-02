using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRest : MonoBehaviour {
    [Fade] public bool isResting = false;

    private PlayerCamera playerCamera;

    private InputAction moveInput;

    void Awake() {
        playerCamera = FindFirstObjectByType<PlayerCamera>();
    }

    void Start() {
        moveInput = InputSystem.actions.FindAction("Move");
    }

    void Update() {
        if (!isResting) return;

        if (moveInput.ReadValue<Vector2>().magnitude != 0f) SetResting(false, null);
    }

    public void SetResting(bool state, Transform restCameraPosition) {
        isResting = state;

        if (!state) return;

        if (playerCamera == null) playerCamera = FindFirstObjectByType<PlayerCamera>();

        playerCamera.playerBody.transform.position = restCameraPosition.position;
        playerCamera.SetCameraLimitAngle(restCameraPosition.eulerAngles.y);
        playerCamera.SetCameraFacingDirection(restCameraPosition.transform.forward);
    }
}

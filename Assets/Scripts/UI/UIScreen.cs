using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScreen : MonoBehaviour {
    void OnEnable() {
        Cursor.lockState = CursorLockMode.None;
    }

    void Start() {
        Show();
    }

    public void Show() {
        gameObject.SetActive(true);

        Button[] buttonsInScreen = GetComponentsInChildren<Button>();

        if (buttonsInScreen.Length > 0) {
            EventSystem.current.firstSelectedGameObject = buttonsInScreen[0].gameObject;
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}

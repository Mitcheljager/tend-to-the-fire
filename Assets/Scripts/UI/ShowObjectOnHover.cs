using UnityEngine;
using UnityEngine.EventSystems;

public class ShowObjectOnHover : MonoBehaviour {
    public GameObject hoverObject;

    void OnEnable() {
        hoverObject.SetActive(false);
    }

    void OnDisable() {
        hoverObject.SetActive(false);
    }

    void Update() {
        if (EventSystem.current.currentSelectedGameObject == gameObject) {
            hoverObject.SetActive(true);
        } else {
            hoverObject.SetActive(false);
        }
    }
}

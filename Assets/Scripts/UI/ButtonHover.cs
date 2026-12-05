using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    public TMP_Text textElement;
    public Color hoverColor = Color.red;
    public Vector3 hoverScale = Vector3.one;

    private Color baseColor;
    private Vector3 baseScale;

    void OnEnable() {
        baseColor = textElement.color;
        baseScale = transform.localScale;
    }

    void OnDisable() {
        Reset();
    }

    void Update() {
        if (EventSystem.current.currentSelectedGameObject == gameObject) {
            Set();
        } else {
            Reset();
        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData) {
        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }

    private void Set() {
        textElement.color = hoverColor;
        transform.localScale = hoverScale;
    }

    private void Reset() {
        textElement.color = baseColor;
        transform.localScale = baseScale;
    }
}

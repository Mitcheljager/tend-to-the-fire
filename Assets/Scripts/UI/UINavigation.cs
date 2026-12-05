using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;

public class UINavigation : MonoBehaviour {
    public UIScreenManager UIScreenManager;
    public float scrollPadding = 200f;

    private InputSystemUIInputModule UIInput;
    private List<GameObject> allValidUIElements = new();
    private int currentSelectedIndex = 0;
    private bool isAwaitingRelease = false;
    private ScrollRect currentUIScreenScrollRect;

    void Start() {
        UIInput = FindFirstObjectByType<InputSystemUIInputModule>();
    }

    void Update() {
        if (!UIInput.move.action.WasPressedThisFrame()) {
            isAwaitingRelease = false;
            return;
        }

        if (isAwaitingRelease) return;

        isAwaitingRelease = true;

        Vector2 navigationDirection = UIInput.move.action.ReadValue<Vector2>();

        if (navigationDirection.y == -1) SetNextElement();
        if (navigationDirection.y == 1) SetPreviousElement();
    }

    public void SetNavigableElements() {
        allValidUIElements.Clear();

        AddValidUIElementsToList(UIScreenManager.currentUIScreen.transform, allValidUIElements);

        EventSystem.current.firstSelectedGameObject = allValidUIElements[0];
        SetCurrentSelectedOnIndex(0);

        currentUIScreenScrollRect = UIScreenManager.currentUIScreen.gameObject.GetComponentInChildren<ScrollRect>();

        Debug.Log(currentUIScreenScrollRect);
    }

    private void AddValidUIElementsToList(Transform target, List<GameObject> list) {
        foreach(Transform child in target) {
            if (!child.gameObject.activeSelf) continue;

            if (child.GetComponent<Button>() != null || child.GetComponent<Slider>() != null) {
                list.Add(child.gameObject);
            }

            AddValidUIElementsToList(child, list);
        }
    }

    private void SetNextElement() {
        SetCurrentSelectedOnIndex(currentSelectedIndex + 1);
    }

    private void SetPreviousElement() {
        SetCurrentSelectedOnIndex(currentSelectedIndex - 1);
    }

    private void SetCurrentSelectedOnIndex(int index) {
        if (index < 0) return;
        if (index > allValidUIElements.Count - 1) return;

        currentSelectedIndex = index;
        EventSystem.current.SetSelectedGameObject(allValidUIElements[index]);

        if (currentUIScreenScrollRect != null) ScrollSelectedIntoView();
    }

    private void ScrollSelectedIntoView() {
        RectTransform rectTransform = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
        ScrollAnchor scrollAnchor = rectTransform.GetComponentInParent<ScrollAnchor>();
        RectTransform anchorRectTransform = scrollAnchor?.GetComponent<RectTransform>();

        float viewportHeight = currentUIScreenScrollRect.viewport.rect.height;
        Vector2 scrollPosition = currentUIScreenScrollRect.content.anchoredPosition;

        float elementTop = rectTransform.anchoredPosition.y + (anchorRectTransform != null ? anchorRectTransform.anchoredPosition.y : 0) + scrollPadding;
        float elementBottom = elementTop - rectTransform.rect.height - (anchorRectTransform != null ? anchorRectTransform.rect.height : 0) - scrollPadding;

        float visibleContentTop = -scrollPosition.y;
        float visibleContentBottom = -scrollPosition.y - viewportHeight;

        float scrollDelta = elementTop > visibleContentTop ? visibleContentTop - elementTop :
                            elementBottom < visibleContentBottom ? visibleContentBottom - elementBottom :
                            0f;

        scrollPosition.y += scrollDelta;
        currentUIScreenScrollRect.content.anchoredPosition = scrollPosition;
    }
}

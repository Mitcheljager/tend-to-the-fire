using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;

public class UINavigation : MonoBehaviour {
    public UIScreenManager UIScreenManager;

    private InputSystemUIInputModule UIInput;
    private List<GameObject> allValidUIElements = new();
    private int currentSelectedIndex = 0;
    private bool isAwaitingRelease = false;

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
    }
}

using System.Collections.Generic;
using UnityEngine;

public class UIScreenManager : MonoBehaviour {
    public List<UIScreen> UIScreens = new();
    public UINavigation UINavigation;
    public UIScreen initialUIScreen;
    [Fade]public UIScreen currentUIScreen = null;

    void Start() {
        foreach(UIScreen UIScreen in UIScreens) {
            if (UIScreen.gameObject.activeSelf) currentUIScreen = UIScreen;
        }

        ShowScreen(currentUIScreen);
    }

    public void ShowScreen(UIScreen newUIScreen) {
        foreach(UIScreen UIScreen in UIScreens) {
            if (UIScreen == newUIScreen) UIScreen.Show();
            else UIScreen.Hide();
        }

        currentUIScreen = newUIScreen;

        UINavigation.SetNavigableElements();
    }

    public bool IsOnInitialUIScreen() {
        return currentUIScreen == initialUIScreen;
    }

    public void Reset() {
        ShowScreen(initialUIScreen);
    }
}

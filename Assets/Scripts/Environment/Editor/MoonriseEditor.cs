using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Moonrise))]
public class MoonriseEditor : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        Moonrise moonrise = (Moonrise)target;

        if (EditorApplication.isPlaying && GUILayout.Button("Restart")) {
            moonrise.RestartMoonrise();
        }
    }
}

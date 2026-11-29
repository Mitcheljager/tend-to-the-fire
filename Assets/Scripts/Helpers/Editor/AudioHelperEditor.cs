using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(AudioHelper))]
public class AudioHelperEditor : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        AudioHelper audioHelper = (AudioHelper)target;

        if (EditorApplication.isPlaying && GUILayout.Button("Play random clip")) {
            audioHelper.PlayRandomClip();
        }
    }
}

using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyFullscreenEffect))]
public class EnemyFullscreenEffectEditor : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        EnemyFullscreenEffect enemyFullscreenEffect = (EnemyFullscreenEffect)target;

        if (GUILayout.Button("Play detect cycle")) {
            enemyFullscreenEffect.PlayOnDetectCycle();
        }
    }
}

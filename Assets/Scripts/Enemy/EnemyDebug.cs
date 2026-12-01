using UnityEngine;
using TMPro;
using System.Collections.Generic;

#if UNITY_EDITOR
public class EnemyDebug : MonoBehaviour {
    public GameObject debugTextPrefab;
    public Transform debugUIParent;

    private bool isVisible = false;

    private EnemyManager enemyManager;
    private PlayerState playerState;
    private List<GameObject> debugUIObjectsPerEnemy = new();

    void Start() {
        enemyManager = FindFirstObjectByType<EnemyManager>();
        playerState = FindFirstObjectByType<PlayerState>();
    }

    void Update() {
        if (isVisible) Rerender();

        if (new Controls().keyboard.f3Key.wasPressedThisFrame) {
            if (isVisible) {
                Hide();
            } else {
                Show();
            }
        }
    }

    private void Show() {
        isVisible = true;

        while(debugUIObjectsPerEnemy.Count < enemyManager.enemies.Count) {
            GameObject instantiatedObject = Instantiate(debugTextPrefab);
            instantiatedObject.transform.SetParent(debugUIParent);
            debugUIObjectsPerEnemy.Add(instantiatedObject);
        }

        int index = 0;
        foreach(GameObject debugGameObject in debugUIObjectsPerEnemy) {
            Enemy enemy = enemyManager.enemies[index];

            debugGameObject.transform.position = Camera.main.WorldToScreenPoint(enemy.transform.position);

            float distance = Vector3.Distance(playerState.transform.position, enemy.transform.position);
            EnemyNavigation enemyNavigation = enemy.GetComponent<EnemyNavigation>();

            TMP_Text text = debugGameObject.GetComponent<TMP_Text>();

            if (debugGameObject.transform.position.z < 0f) {
                text.text = "";
            } else {
                text.text = Mathf.Round(distance) + "m" + (distance < enemyNavigation.enemyFindPlayer.range ? " (In range)" : "");
            }

            if (enemyNavigation.isFollowingPlayer) {
                text.color = Color.red;
            }
        }
    }

    private void Hide() {
        isVisible = false;

        while (debugUIObjectsPerEnemy.Count > 0) {
            GameObject.Destroy(debugUIObjectsPerEnemy[0]);
            debugUIObjectsPerEnemy.RemoveAt(0);
        }
    }

    private void Rerender() {
        Show();
    }
}
#endif

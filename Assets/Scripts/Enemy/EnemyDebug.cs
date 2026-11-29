using UnityEngine;
using TMPro;

#if UNITY_EDITOR
public class EnemyDebug : MonoBehaviour {
    public GameObject debugTextPrefab;
    public Transform debugUIParent;

    private bool isVisible = false;

    private EnemyManager enemyManager;
    private PlayerState playerState;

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

        foreach(Enemy enemy in enemyManager.enemies) {
            GameObject instantiatedObject = Instantiate(debugTextPrefab);
            instantiatedObject.transform.SetParent(debugUIParent);
            instantiatedObject.transform.position = Camera.main.WorldToScreenPoint(enemy.transform.position);

            if (instantiatedObject.transform.position.z < 0f) {
                GameObject.Destroy(instantiatedObject);
                return;
            }

            float distance = Vector3.Distance(playerState.transform.position, enemy.transform.position);
            EnemyNavigation enemyNavigation = enemy.GetComponent<EnemyNavigation>();

            TMP_Text text = instantiatedObject.GetComponent<TMP_Text>();
            text.text = Mathf.Round(distance) + "m" + (distance < enemyNavigation.enemyFindPlayer.range ? " (In range)" : "");

            if (enemyNavigation.isFollowingPlayer) {
                text.color = Color.red;
            }
        }
    }

    private void Hide() {
        isVisible = false;

        foreach (Transform child in debugUIParent.transform) {
            GameObject.Destroy(child.gameObject);
        }
    }

    private void Rerender() {
        Hide();
        Show();
    }
}
#endif

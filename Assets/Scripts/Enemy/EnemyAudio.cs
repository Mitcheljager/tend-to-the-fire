using UnityEngine;
using System.Collections.Generic;

public class EnemyAudio : MonoBehaviour {
    public EnemyNavigation enemyNavigation;
    public EnemyFullscreenEffect enemyFullscreenEffect;
    public AudioHelper[] audioHelpersFollowing;
    public AudioHelper[] audioHelpersDetect;
    public float followingAudioMaxDistance = 50f;
    public float followingAudioLerpSpeed = 1f;

    private List<float> initialFollowingAudioMaxDistances = new();

    private bool hasStoppedFollowing = true;

    void Start() {
        foreach(AudioHelper audioHelper in audioHelpersFollowing) {
            initialFollowingAudioMaxDistances.Add(audioHelper.audioSource.maxDistance);
        }
    }

    void Update() {
        int index = 0;

        foreach(AudioHelper audioHelper in audioHelpersFollowing) {
            float followingAudioMaxRangeTarget = enemyNavigation.isFollowingPlayer ? followingAudioMaxDistance : initialFollowingAudioMaxDistances[index];
            audioHelper.audioSource.maxDistance = Mathf.Lerp(audioHelper.audioSource.maxDistance, followingAudioMaxRangeTarget, followingAudioLerpSpeed * Time.deltaTime);
            index++;
        }

        if (enemyNavigation.isFollowingPlayer && hasStoppedFollowing) {
            foreach(AudioHelper audioHelper in audioHelpersDetect) {
                audioHelper.PlayRandomClip();

                if (enemyFullscreenEffect != null) enemyFullscreenEffect.PlayOnDetectCycle();
            }

            hasStoppedFollowing = false;
        }

        if (!enemyNavigation.isFollowingPlayer && !hasStoppedFollowing) {
            hasStoppedFollowing = true;
        }
    }
}

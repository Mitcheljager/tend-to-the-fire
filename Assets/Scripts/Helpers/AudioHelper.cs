using System.Collections;
using UnityEngine;
using Random=UnityEngine.Random;

[RequireComponent(typeof(AudioSource))]
public class AudioHelper : MonoBehaviour {
    [Header("Config")]
    public float minPitch = 1f;
    public float maxPitch = 1f;
    public float delay = 0f;
    public bool playAtPoint = false;
    public bool avoidRepeats = false;
    [Header("Clips")]
    public AudioClip[] audioClips;
    [Header("State")]
    [Fade] public AudioSource audioSource;
    [Fade][Tooltip("Modify the given pitch by a multiplier, only controlled through script")] public float pitchMultiplier = 1f;

    private int lastIndex = -1;

    private class PropertyRange {
        public float min;
        public float max;

        public PropertyRange(float min, float max) {
            this.min = min;
            this.max = max;
        }
    }

    void OnDrawGizmosSelected() {
        Debug.DrawLine(transform.position, Camera.main.transform.position);
    }

    void Awake() {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayRandomClip() {
        if (delay > 0f) {
            StartCoroutine(PlayDelayed());
        } else {
            Play();
        }
    }

    public float GetRandomPitch() {
        return Random.Range(minPitch, maxPitch) * pitchMultiplier;
    }

    public AudioClip GetRandomClip() {
        if (audioClips.Length == 0) return null;

        int randomIndex = GetRandomClipIndex();
        while (avoidRepeats && randomIndex == lastIndex && audioClips.Length > 1) {
            randomIndex = GetRandomClipIndex();
        }

        lastIndex = randomIndex;

        return audioClips[randomIndex];
    }

    private void Play() {
        float pitch = GetRandomPitch();
        AudioClip randomClip = GetRandomClip();

        if (randomClip == null) return;

        audioSource.pitch = pitch;

        if (playAtPoint) {
            PlayClipAtPoint(randomClip);
        } else {
            audioSource.PlayOneShot(randomClip);
        }
    }

    private int GetRandomClipIndex() {
        return Random.Range(0, audioClips.Length);
    }

    private IEnumerator PlayDelayed() {
        yield return new WaitForSeconds(delay);

        Play();
    }

    private void PlayClipAtPoint(AudioClip clip) {
        GameObject copiedGameObject = GameObject.Instantiate(this.gameObject);
        AudioSource copiedAudioSource = copiedGameObject.GetComponent<AudioSource>();

        copiedGameObject.transform.position = transform.position;
        copiedGameObject.transform.name = transform.name + " (AudioHelper PlayClipAtPoint)";

        copiedAudioSource.clip = clip;
        copiedAudioSource.PlayOneShot(clip);

        Destroy(copiedGameObject, copiedAudioSource.clip.length);
    }
}

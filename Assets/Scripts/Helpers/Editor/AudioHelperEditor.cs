using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(AudioHelper))]
public class AudioHelperEditor : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        AudioHelper audioHelper = (AudioHelper)target;

        if (!EditorApplication.isPlaying && GUILayout.Button("Play random clip (not in play mode, up to 5 seconds)")) {
            AudioClip clip = audioHelper.GetRandomClip();
            float pitch = audioHelper.GetRandomPitch();

            GameObject copiedGameObject = GameObject.Instantiate(audioHelper.gameObject);
            AudioSource copiedAudioSource = copiedGameObject.GetComponent<AudioSource>();

            copiedAudioSource.pitch = pitch;
            copiedAudioSource.maxDistance = 50000f;
            copiedAudioSource.spatialBlend = 0f;
            copiedAudioSource.playOnAwake = false;
            copiedAudioSource.loop = false;

            copiedGameObject.transform.position = audioHelper.transform.position;
            copiedGameObject.transform.name = audioHelper.transform.name + " (AudioHelper PlayClipAtPoint)";

            copiedAudioSource.clip = clip;
            copiedAudioSource.PlayOneShot(clip);

            DestroyAfterDelay(copiedGameObject, copiedAudioSource.clip.length);
        }

        if (EditorApplication.isPlaying && GUILayout.Button("Play random clip")) {
            audioHelper.PlayRandomClip();
        }
    }

    private async void DestroyAfterDelay(GameObject gameObject, float seconds) {
        await Task.Delay(Mathf.CeilToInt(Mathf.Min(seconds, 5f) * 1000));

        DestroyImmediate(gameObject);
    }
}

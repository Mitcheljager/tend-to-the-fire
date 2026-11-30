using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioHelper))]
[RequireComponent(typeof(AudioReverbFilter))]
[RequireComponent(typeof(AudioLowPassFilter))]
public class ReverbDistantAudio : MonoBehaviour {
    public float maxDistance = 30f;
    [Header("Low pass")]
    public Vector2 lowPassRange = new(1500, 22000);

    private PlayerState playerState;
    private AudioHelper audioHelper;
    private AudioReverbFilter reverbFilter;
    private AudioLowPassFilter lowpassFilter;

    private class PropertyRange {
        public float min;
        public float max;

        public PropertyRange(float min, float max) {
            this.min = min;
            this.max = max;
        }
    }

    private readonly Dictionary<string, PropertyRange> reverbValues = new() {
        { "decayHFRatio", new PropertyRange(1f, 0.3f) },
        { "decayTime", new PropertyRange(1f, 10f) },
        { "density", new PropertyRange(0f, 100f) },
        { "diffusion", new PropertyRange(0f, 100f) },
        { "reflectionsLevel", new PropertyRange(-2600f, -400f) },
        { "reverbDelay", new PropertyRange(0.011f, 0.03f) },
        { "reverbLevel", new PropertyRange(0f, 1000f) },
        { "room", new PropertyRange(-10000f, -1000f) },
        { "roomHF", new PropertyRange(-10000f, -1000f) },
    };

    void Start() {
        playerState = FindAnyObjectByType<PlayerState>();
        audioHelper = GetComponent<AudioHelper>();
        reverbFilter = GetComponent<AudioReverbFilter>();
        lowpassFilter = GetComponent<AudioLowPassFilter>();

        SetReverb();
    }

    void Update() {
        // Only set while not playing to avoid the sound shifting as it plays
        if (!audioHelper.audioSource.isPlaying || audioHelper.audioSource.loop) SetReverb();
    }

    private void SetReverb() {
        float distance = Vector3.Distance(transform.position, playerState.transform.position);
        float normalizedDistance = Mathf.Clamp01(distance / maxDistance);

        audioHelper.audioSource.pitch = audioHelper.maxPitch - (audioHelper.maxPitch - audioHelper.minPitch) * normalizedDistance;

        if (distance > audioHelper.audioSource.maxDistance) return;

        foreach (var entry in reverbValues) {
            float normalizedValue = entry.Value.min + ((entry.Value.max - entry.Value.min) * normalizedDistance);
            typeof(AudioReverbFilter).GetProperty(entry.Key).SetValue(reverbFilter, normalizedValue);
        }

        lowpassFilter.cutoffFrequency = lowPassRange.y - (lowPassRange.y - lowPassRange.x) * normalizedDistance;
    }
}

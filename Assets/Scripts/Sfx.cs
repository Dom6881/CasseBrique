using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Petit synthétiseur de bips : génère les sons à la volée (aucun fichier audio requis).
/// </summary>
public static class Sfx
{
    private static readonly Dictionary<float, AudioClip> clips = new Dictionary<float, AudioClip>();
    private static AudioSource source;

    public static void Play(float frequency, float duration = 0.08f, float volume = 0.4f)
    {
        if (!clips.TryGetValue(frequency, out var clip))
        {
            int sampleRate = AudioSettings.outputSampleRate;
            clip = AudioClip.Create("beep" + frequency, (int)(sampleRate * duration), 1, sampleRate, false);
            var samples = new float[clip.samples];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Sinus + enveloppe exponentielle = "bip" propre
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * Mathf.Exp(-t * 25f) * volume;
            }
            clip.SetData(samples, 0);
            clips[frequency] = clip;
        }

        if (source == null)
        {
            var go = new GameObject("Sfx");
            source = go.AddComponent<AudioSource>();
            Object.DontDestroyOnLoad(go);
        }
        source.PlayOneShot(clip);
    }
}

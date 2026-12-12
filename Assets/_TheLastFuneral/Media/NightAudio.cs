using System.Collections.Generic;
using UnityEngine;

/// <summary>Local playback only. The shift controller sends short event names to each peer.</summary>
public static class NightAudio
{
    private static AudioSource ambience, effects;
    private static bool muted;
    private static readonly Dictionary<string, AudioClip> Cues = new Dictionary<string, AudioClip>();
    private static readonly Dictionary<string, float> LastPlayed = new Dictionary<string, float>();

    public static void Begin()
    {
        if (ambience || Application.isBatchMode) return;
        Cues.Clear();
        LastPlayed.Clear();
        foreach (var clip in Resources.LoadAll<AudioClip>("Night"))
            Cues[clip.name] = clip;

        var bus = new GameObject("Churchyard • score and effects");
        ambience = bus.AddComponent<AudioSource>();
        effects = bus.AddComponent<AudioSource>();
        effects.playOnAwake = ambience.playOnAwake = false;
        effects.mute = ambience.mute = muted;
        ambience.loop = true;
        ambience.volume = .26f;
        if (Cues.TryGetValue("waltz", out var music))
        {
            ambience.clip = music;
            ambience.Play();
        }
    }

    public static void Play(string cue)
    {
        if (muted || string.IsNullOrEmpty(cue)) return;
        Begin();
        if (!effects || !Cues.TryGetValue(cue, out var sound)) return;

        // Coalesce simultaneous crew interactions before summing the mix.
        float now = Time.unscaledTime;
        if (LastPlayed.TryGetValue(cue, out var last) && now - last < .085f) return;
        LastPlayed[cue] = now;
        float gain = cue switch
        {
            "click" => .23f,
            "water" or "dig" or "drop" or "pickup" => .46f,
            "bell" or "win" or "escape" => .74f,
            _ => .58f
        };
        effects.PlayOneShot(sound, gain);
    }

    public static void At(string cue,Vector3 point)
    {
        if(!muted && effects && Cues.TryGetValue(cue,out var clip))
            AudioSource.PlayClipAtPoint(clip,point,.54f);
    }

    public static void Mute(bool muted)
    {
        NightAudio.muted = muted;
        if (ambience) ambience.mute = muted;
        if (effects) effects.mute = muted;
    }
}

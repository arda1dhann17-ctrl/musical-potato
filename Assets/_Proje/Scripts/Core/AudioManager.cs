using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sesleri Resources/Audio klasöründen yükler ve çalar.
/// Yeni bir ses eklemek için .wav dosyasını o klasöre koyup adıyla çağırman yeterli.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    AudioSource ambience, music, heartbeat;
    readonly AudioSource[] oneShots = new AudioSource[10];
    int nextOneShot;
    float ambienceTarget, musicTarget, heartbeatTarget;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        ambience = MakeSource("Ortam", true);
        music = MakeSource("Müzik", true);
        heartbeat = MakeSource("Kalp", true);
        for (int i = 0; i < oneShots.Length; i++)
        {
            oneShots[i] = MakeSource("Tek Ses " + i, false);
            oneShots[i].ignoreListenerPause = true;
        }
        music.ignoreListenerPause = true;
    }

    AudioSource MakeSource(string name, bool loop)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var s = go.AddComponent<AudioSource>();
        s.loop = loop;
        s.playOnAwake = false;
        s.spatialBlend = 0f;
        return s;
    }

    public static AudioClip Clip(string name)
    {
        if (Instance == null) return Resources.Load<AudioClip>("Audio/" + name);
        if (!Instance.cache.TryGetValue(name, out var clip))
        {
            clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip == null) Debug.LogWarning("Ses bulunamadı: " + name);
            Instance.cache[name] = clip;
        }
        return clip;
    }

    /// <summary>Kulağın dibinde (2D) bir kez çalar.</summary>
    public static void Play2D(string name, float volume = 1f, float pitch = 1f)
    {
        if (Instance == null) return;
        var clip = Clip(name);
        if (clip == null) return;
        // Her ses kendi kaynağında çalar; böylece perdesi diğerlerini etkilemez.
        var src = Instance.oneShots[Instance.nextOneShot];
        Instance.nextOneShot = (Instance.nextOneShot + 1) % Instance.oneShots.Length;
        src.Stop();
        src.clip = clip;
        src.pitch = pitch;
        src.volume = volume;
        src.Play();
    }

    /// <summary>Dünyada bir noktada (3D) bir kez çalar.</summary>
    public static void PlayAt(string name, Vector3 pos, float volume = 1f, float maxDistance = 30f, float pitch = 1f)
    {
        var clip = Clip(name);
        if (clip == null) return;
        var go = new GameObject("Ses: " + name);
        go.transform.position = pos;
        var s = go.AddComponent<AudioSource>();
        Setup3D(s, maxDistance);
        s.clip = clip;
        s.volume = volume;
        s.pitch = pitch;
        s.Play();
        Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.1f);
    }

    public static void Setup3D(AudioSource s, float maxDistance)
    {
        s.spatialBlend = 1f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.minDistance = 1f;
        s.maxDistance = maxDistance;
        s.dopplerLevel = 0f;
        s.playOnAwake = false;
    }

    public void SetAmbience(string clipName, float volume)
    {
        SetLoop(ambience, clipName);
        ambienceTarget = volume;
    }

    public void SetMusic(string clipName, float volume)
    {
        SetLoop(music, clipName);
        musicTarget = volume;
    }

    /// <summary>0 = sakin, 1 = çok korkmuş.</summary>
    public void SetFear(float fear)
    {
        if (heartbeat.clip == null) heartbeat.clip = Clip("kalp");
        if (!heartbeat.isPlaying) heartbeat.Play();
        heartbeatTarget = Mathf.Clamp01((fear - 0.15f) * 1.3f) * 0.9f;
        heartbeat.pitch = Mathf.Lerp(0.95f, 1.9f, fear);
    }

    static void SetLoop(AudioSource s, string clipName)
    {
        var clip = string.IsNullOrEmpty(clipName) ? null : Clip(clipName);
        if (s.clip == clip && (clip == null || s.isPlaying)) return;
        s.clip = clip;
        if (clip != null) { s.volume = 0f; s.Play(); }
        else s.Stop();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        ambience.volume = Mathf.MoveTowards(ambience.volume, ambienceTarget, dt * 0.4f);
        music.volume = Mathf.MoveTowards(music.volume, musicTarget, dt * 0.4f);
        heartbeat.volume = Mathf.MoveTowards(heartbeat.volume, heartbeatTarget, dt * 1.5f);
    }
}

using UnityEngine;

/// <summary>
/// Plays small procedural sound effects without external audio files.
/// </summary>
public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;

    private AudioSource audioSource;
    private AudioClip laserClip;
    private AudioClip starClip;
    private AudioClip shieldClip;
    private AudioClip gameOverClip;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.75f;

        laserClip = CreateTone("Laser", 0.12f, 880f, 1320f, 0.45f);
        starClip = CreateTone("Star", 0.22f, 660f, 1180f, 0.55f);
        shieldClip = CreateTone("Shield", 0.28f, 420f, 980f, 0.5f);
        gameOverClip = CreateTone("GameOver", 0.55f, 220f, 80f, 0.6f);
    }

    public static void PlayLaser()
    {
        GetOrCreate().Play(instance.laserClip, 0.6f);
    }

    public static void PlayStar()
    {
        GetOrCreate().Play(instance.starClip, 0.8f);
    }

    public static void PlayShield()
    {
        GetOrCreate().Play(instance.shieldClip, 0.75f);
    }

    public static void PlayGameOver()
    {
        GetOrCreate().Play(instance.gameOverClip, 0.9f);
    }

    private static SoundManager GetOrCreate()
    {
        if (instance != null)
        {
            return instance;
        }

        GameObject soundObject = new GameObject("SoundManager");
        return soundObject.AddComponent<SoundManager>();
    }

    private void Play(AudioClip clip, float volume)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    private static AudioClip CreateTone(string clipName, float duration, float startFrequency, float endFrequency, float volume)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float normalized = i / (float)(sampleCount - 1);
            float frequency = Mathf.Lerp(startFrequency, endFrequency, normalized);
            float envelope = Mathf.Sin(Mathf.PI * normalized);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}

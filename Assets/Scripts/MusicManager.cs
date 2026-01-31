using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField, Range(0f, 1f)] private float baseVolume = 0.5f;

    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
        }
        musicSource.loop = true;
        musicSource.volume = baseVolume;
    }

    public void Play(AudioClip track, float fadeInSeconds = 1f)
    {
        if (track == null) return;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);

        musicSource.clip = track;
        musicSource.Play();

        if (fadeInSeconds > 0f)
        {
            musicSource.volume = 0f;
            fadeRoutine = StartCoroutine(FadeTo(baseVolume, fadeInSeconds));
        }
        else
        {
            musicSource.volume = baseVolume;
        }
    }

    public void FadeOut(float seconds)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(0f, seconds, stopWhenDone: true));
    }

    public void FadeToVolume(float target, float seconds)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(target, seconds));
    }

    private IEnumerator FadeTo(float target, float seconds, bool stopWhenDone = false)
    {
        seconds = Mathf.Max(0.01f, seconds);

        float start = musicSource.volume;
        float t = 0f;

        while (t < seconds)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / seconds);
            u = u * u * (3f - 2f * u); // smoothstep
            musicSource.volume = Mathf.Lerp(start, target, u);
            yield return null;
        }

        musicSource.volume = target;

        if (stopWhenDone && Mathf.Approximately(target, 0f))
            musicSource.Stop();

        fadeRoutine = null;
    }
}

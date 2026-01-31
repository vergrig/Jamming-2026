using System.Collections;
using TMPro;
using UnityEngine;

public class DayTitleCardUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI text;

    [Header("Timings")]
    [SerializeField] private float fadeIn = 0.6f;
    [SerializeField] private float hold = 1.0f;
    [SerializeField] private float fadeOut = 0.6f;

    private Coroutine routine;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    public void ShowDay(int dayNumber)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine(dayNumber));
    }

    private IEnumerator ShowRoutine(int dayNumber)
    {
        if (text != null)
            text.text = $"Day {dayNumber}";

        // Fade in
        yield return Fade(0f, 1f, fadeIn);

        // Hold
        float t = 0f;
        while (t < hold)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // Fade out
        yield return Fade(1f, 0f, fadeOut);

        routine = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (canvasGroup == null) yield break;

        duration = Mathf.Max(0.01f, duration);
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / duration);

            // SmoothStep easing
            u = u * u * (3f - 2f * u);

            canvasGroup.alpha = Mathf.Lerp(from, to, u);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}

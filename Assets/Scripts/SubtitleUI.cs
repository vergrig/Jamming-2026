using System.Collections;
using TMPro;
using UnityEngine;

public class SubtitleUI : MonoBehaviour
{
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Fade")]
    [SerializeField] private float fadeIn = 0.12f;
    [SerializeField] private float fadeOut = 0.12f;

    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
        if (subtitleText != null)
            subtitleText.text = "";
    }

    private void OnEnable()
    {
        if (dialogueManager == null) return;

        dialogueManager.OnSubtitleLineStarted += ShowSubtitle;
        dialogueManager.OnSubtitleCleared += ClearSubtitle;
    }

    private void OnDisable()
    {
        if (dialogueManager == null) return;

        dialogueManager.OnSubtitleLineStarted -= ShowSubtitle;
        dialogueManager.OnSubtitleCleared -= ClearSubtitle;
    }

    private void ShowSubtitle(string line)
    {
        if (subtitleText == null || canvasGroup == null) return;

        // If a line has no subtitle text, just hide
        if (string.IsNullOrWhiteSpace(line))
        {
            ClearSubtitle();
            return;
        }

        subtitleText.text = line;
        StartFadeTo(1f, fadeIn);
    }

    private void ClearSubtitle()
    {
        if (subtitleText == null || canvasGroup == null) return;

        StartFadeTo(0f, fadeOut, clearTextAtEnd: true);
    }

    private void StartFadeTo(float target, float duration, bool clearTextAtEnd = false)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(target, duration, clearTextAtEnd));
    }

    private IEnumerator FadeRoutine(float target, float duration, bool clearTextAtEnd)
    {
        duration = Mathf.Max(0.01f, duration);
        float start = canvasGroup.alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / duration);
            u = u * u * (3f - 2f * u); // smoothstep
            canvasGroup.alpha = Mathf.Lerp(start, target, u);
            yield return null;
        }

        canvasGroup.alpha = target;

        if (clearTextAtEnd && Mathf.Approximately(target, 0f))
            subtitleText.text = "";

        fadeRoutine = null;
    }
}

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

    private void ShowSubtitle(SubtitleLine line)
    {
        if (string.IsNullOrWhiteSpace(line.text))
        {
            ClearSubtitle();
            return;
        }

        string speakerName = "";       
        if (line.speaker != null)
        {
            speakerName = line.speaker.displayName;
        }
        string color = "#FFFFFF";     
        if (line.speaker != null)
        {
            color = line.speaker.nameColorHex;
        }

        if (!string.IsNullOrEmpty(speakerName))
            subtitleText.text = $"<color={color}>{speakerName}:</color> {line.text}";
        else
            subtitleText.text = line.text;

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
            u = u * u * (3f - 2f * u); 
            canvasGroup.alpha = Mathf.Lerp(start, target, u);
            yield return null;
        }

        canvasGroup.alpha = target;

        if (clearTextAtEnd && Mathf.Approximately(target, 0f))
            subtitleText.text = "";

        fadeRoutine = null;
    }
}

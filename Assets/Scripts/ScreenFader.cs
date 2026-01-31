using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 1f; // start black
    }

    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (canvasGroup == null) yield break;

        duration = Mathf.Max(0.01f, duration);
        float start = canvasGroup.alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / duration);
            u = u * u * (3f - 2f * u); // smoothstep
            canvasGroup.alpha = Mathf.Lerp(start, targetAlpha, u);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    public void SetInstant(float alpha)
    {
        if (canvasGroup != null) canvasGroup.alpha = alpha;
    }
}
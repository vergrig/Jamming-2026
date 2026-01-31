using System;
using System.Collections;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private float defaultGapBetweenLines = 0.1f;

    public event Action OnSubtitleCleared;
    public event Action<SubtitleLine> OnSubtitleLineStarted;

    public event Action OnDialogueFinished;

    private Coroutine routine;

    private void Awake()
    {
        if (voiceSource == null)
        {
            voiceSource = gameObject.AddComponent<AudioSource>();
            voiceSource.playOnAwake = false;
        }
    }

    public void Play(DialogueSequence sequence)
    {
        if (sequence == null || sequence.lines == null || sequence.lines.Length == 0)
        {
            // just in case?
            OnDialogueFinished?.Invoke();
            return;
        }

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(PlayRoutine(sequence));
    }

    public void Stop()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        voiceSource.Stop();
        OnSubtitleCleared?.Invoke();
    }

    private IEnumerator PlayRoutine(DialogueSequence sequence)
    {
        foreach (var line in sequence.lines)
        {
            if (line == null || line.clip == null) continue;

            OnSubtitleLineStarted?.Invoke(new SubtitleLine(line.speaker, line.subtitle));

            voiceSource.clip = line.clip;
            voiceSource.Play();

            while (voiceSource.isPlaying)
                yield return null;

            OnSubtitleCleared?.Invoke();

            float gap = defaultGapBetweenLines + Mathf.Max(0f, line.extraDelay);
            if (gap > 0f)
                yield return new WaitForSeconds(gap);
        }

        routine = null;
        OnDialogueFinished?.Invoke();
    }
}

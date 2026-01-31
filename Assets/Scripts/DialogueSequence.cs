using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Dialogue Sequence")]
public class DialogueSequence : ScriptableObject
{
    [Serializable]
    public class Line
    {
        public AudioClip clip;

        [TextArea]
        public string subtitle;
        public SpeakerProfile speaker;
        
        [Tooltip("Optional extra pause after this line.")]
        public float extraDelay;
    }

    public Line[] lines;
}

[CreateAssetMenu(menuName = "Audio/Speaker Profile")]
public class SpeakerProfile : ScriptableObject
{
    public string displayName;

    public string nameColorHex = "#FFFFFF";

}

public struct SubtitleLine
{
    public SpeakerProfile speaker;
    public string text;

    public SubtitleLine(SpeakerProfile speaker, string text)
    {
        this.speaker = speaker;
        this.text = text;
    }
}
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
        public string subtitle; // later: you can add speaker, timing, etc.
        
        [Tooltip("Optional extra pause after this line.")]
        public float extraDelay;
    }

    public Line[] lines;
}
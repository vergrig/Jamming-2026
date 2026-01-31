using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RoomManager : MonoBehaviour
{
    [Header("Visibility / Authoring")]
    [Tooltip("Assign the child that contains all room visuals/colliders/props. This will be toggled on/off.")]
    [SerializeField] private GameObject roomRoot;

    [Tooltip("If true, this room starts visible at runtime.")]
    [SerializeField] private bool startRevealed = false;

    [Header("Progress Tracking")]
    [Tooltip("Optional: assign a root to scan for WrongObjects; if null, scans roomRoot or this transform.")]
    [SerializeField] private Transform contentsRoot;

    [SerializeField] private int totalWrongObjects;
    [SerializeField] private int solvedWrongObjects;

    [Header("Room Linking")]
    [Tooltip("Next room in the curated sequence.")]
    public RoomManager nextRoom;

    [Tooltip("Wall (or blocker) to disable when THIS room is revealed. Often this wall is located in the PREVIOUS room.")]
    public GameObject wallFromPrevious;

    [Tooltip("If true, when this room is solved it will reveal nextRoom automatically.")]
    [SerializeField] private bool autoRevealNextOnSolved = true;

    [Header("Events")]
    public UnityEvent onRoomSolved;

    private readonly HashSet<WrongObject> wrongObjects = new HashSet<WrongObject>();
    private bool isSolved;
    private bool isRevealed;

    [Header("Calendar Gate")]
    [SerializeField] private Interactable calendarInteractable;
    [SerializeField] private GameObject calendarNormal;
    [SerializeField] private GameObject calendarHighlight;

    [SerializeField] private Transform nextRoomLookTarget;
    [SerializeField] private float lookDuration = 0.8f;

    [Header("Day Number")]
    [SerializeField] private int dayNumber = 1;
    [SerializeField] private DayTitleCardUI dayTitleUI;

    [Header("Dialogue")]
    [SerializeField] private DialogueSequence dialogueSequence;
    [SerializeField] private DialogueManager dialogueManager;

    [Header("Music")]
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private AudioClip musicSequence;
    [SerializeField] private float fadeInSeconds = 1f;

    [Header("Calendar SFX")]
    [SerializeField] private AudioSource calendarDingSource;
    [SerializeField] private AudioClip calendarDingClip;
    [SerializeField, Range(0f, 1f)] private float calendarDingVolume = 1f;

    [Header("Nagging Lights")]
    [SerializeField] private NaggingLightsManager naggingManager;
    

    private bool tasksSolved;
    private bool dialogueFinished;
    private bool alreadyClicked = false;

    private void Awake()
    {
        CacheWrongObjects();

        if (dayNumber == 1) {
            dayTitleUI?.ShowDay(dayNumber);
        }
    }

    private void Start()
    {
        if (startRevealed)
        {
            Reveal();
            musicManager.Play(musicSequence, fadeInSeconds);
        }
        else 
        {
            SetRevealed(startRevealed, openWall: startRevealed);
        }
        
        if (calendarHighlight != null) calendarHighlight.SetActive(false);
        if (calendarNormal != null) calendarNormal.SetActive(true);
        if (calendarInteractable != null) calendarInteractable.enabled = false;
    }

    public void BeginRoomIntro()
    {
        // show day title card + start dialogue
        SubscribeDialogue();
        dayTitleUI?.ShowDay(dayNumber);

        if (dialogueManager != null)
        {
            dialogueManager.OnDialogueFinished -= HandleDialogueFinished;
            dialogueManager.OnDialogueFinished += HandleDialogueFinished;
            dialogueManager.Play(dialogueSequence);
        }
        else
        {
            dialogueFinished = true;
        }

        TryEnableCalendarGate();
    }

    private void CacheWrongObjects()
    {
        wrongObjects.Clear();

        Transform scanRoot = contentsRoot;

        if (scanRoot == null)
        {
            if (roomRoot != null) scanRoot = roomRoot.transform;
            else scanRoot = transform;
        }

        var found = scanRoot.GetComponentsInChildren<WrongObject>(includeInactive: true);
        foreach (var wo in found)
            wrongObjects.Add(wo);

        totalWrongObjects = wrongObjects.Count;
        Debug.Log($"Room {name}, {totalWrongObjects} wrong objects found.");
        solvedWrongObjects = 0; // v1 assumes nothing is pre-solved
    }

    public void NotifyWrongObjectSolved(WrongObject wo)
    {
        if (isSolved) return;
        if (!wrongObjects.Contains(wo)) return;

        solvedWrongObjects++;

        if (solvedWrongObjects >= totalWrongObjects)
        {
            isSolved = true;
            tasksSolved = true;
            onRoomSolved?.Invoke();
            TryEnableCalendarGate();

            //if (autoRevealNextOnSolved && nextRoom != null)
                //nextRoom.Reveal();
                // Debug.Log($"Room '{name}' solved! Revealing next room '{nextRoom.name}'.");

        }
    }

    public void Reveal()
    {
        SetRevealed(true, openWall: true);

        tasksSolved = false;
        dialogueFinished = false;

        if (naggingManager != null) 
        {
            naggingManager.SetActiveRoom(this);
        }

        /*if (dialogueManager != null)
        {   
            Debug.Log($"Starting dialogue for room '{name}'.");
            // some weird lifehack I found online prevent audio bugs
            dialogueManager.OnDialogueFinished -= HandleDialogueFinished;
            dialogueManager.OnDialogueFinished += HandleDialogueFinished;
            dialogueManager.Play(dialogueSequence);
        }
        else
        {
            dialogueFinished = true;
        }

        TryEnableCalendarGate();*/
    }

    public void Hide()
    {
        SetRevealed(false, openWall: false);
    }

    private void SetRevealed(bool reveal, bool openWall)
    {
        Debug.Log($"Room '{name}' SetRevealed {reveal}");
        isRevealed = reveal;

        if (roomRoot != null)
            roomRoot.SetActive(reveal);

        // disable the connecting wall when we reveal this room
        if (openWall && wallFromPrevious != null)
            wallFromPrevious.SetActive(false);
    }

    private void EnableCalendarGate()
    {
        if (calendarHighlight != null) calendarHighlight.SetActive(true);
        if (calendarNormal != null) calendarNormal.SetActive(false);

        if (calendarInteractable != null)
            calendarInteractable.enabled = true;

        if (calendarDingSource != null && calendarDingClip != null && !alreadyClicked)
            calendarDingSource.PlayOneShot(calendarDingClip, calendarDingVolume);

        if (naggingManager != null)
            naggingManager.ClearActiveRoom();
    }

    public void OnCalendarClicked()
    {
        if (!isSolved || alreadyClicked) return;
        if (nextRoom == null) return;

        if (calendarHighlight != null) calendarHighlight.SetActive(false);
        if (calendarNormal != null) calendarNormal.SetActive(true);

        alreadyClicked = true;
        nextRoom.Reveal();
        nextRoom.BeginRoomIntro();

        ForcePlayerLookAtNextRoom();
    }

    private void ForcePlayerLookAtNextRoom()
    {
        if (nextRoomLookTarget == null) return;

        var player = FindObjectOfType<FPSController>();
        if (player == null) return;

        player.ForceLookAt(nextRoomLookTarget.position, lookDuration);
    }

    private void HandleDialogueFinished()
    {
        dialogueFinished = true;
        UnsubscribeDialogue();
        TryEnableCalendarGate();
    }

    private void TryEnableCalendarGate()
    {
        if (!isSolved) return;
        if (!dialogueFinished) return;

        EnableCalendarGate();
    }

    private void SubscribeDialogue()
    {
        if (dialogueManager == null) return;
        dialogueManager.OnDialogueFinished -= HandleDialogueFinished;
        dialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void UnsubscribeDialogue()
    {
        if (dialogueManager == null) return;
        dialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    private void OnDisable()
    {
        UnsubscribeDialogue();
    }

    private void OnDestroy()
    {
        UnsubscribeDialogue();
    }

    public List<WrongObject> GetUnsolvedWrongObjects(bool mustBeActiveInHierarchy = true)
    {
        var result = new List<WrongObject>();

        List<WrongObject> nulls = null;

        foreach (var wo in wrongObjects)
        {
            if (wo == null)
            {
                nulls ??= new List<WrongObject>();
                nulls.Add(wo);
                continue;
            }

            if (wo.solved) continue;
            if (mustBeActiveInHierarchy && !wo.gameObject.activeInHierarchy) continue;

            result.Add(wo);
        }

        if (nulls != null)
        {
            foreach (var n in nulls)
                wrongObjects.Remove(n);
        }

        return result;
    }


#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        CacheWrongObjects();
    }
#endif
}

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

    private void Awake()
    {
        // Cache wrong objects for counting (include inactive so authoring is flexible)
        CacheWrongObjects();
    }

    private void Start()
    {
        // Hide in play mode unless it's the starting room
        SetRevealed(startRevealed, openWall: startRevealed);
        
        if (calendarHighlight != null) calendarHighlight.SetActive(false);
        if (calendarNormal != null) calendarNormal.SetActive(true);
        if (calendarInteractable != null) calendarInteractable.enabled = false;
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
            onRoomSolved?.Invoke();

            //if (autoRevealNextOnSolved && nextRoom != null)
                //nextRoom.Reveal();
                // Debug.Log($"Room '{name}' solved! Revealing next room '{nextRoom.name}'.");

            EnableCalendarGate();
        }
    }

    // Call this when you want the room to "pop in"
    public void Reveal()
    {
        SetRevealed(true, openWall: true);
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

        // Only disable the connecting wall when we reveal this room
        if (openWall && wallFromPrevious != null)
            wallFromPrevious.SetActive(false);
    }

    private void EnableCalendarGate()
    {
        if (calendarHighlight != null) calendarHighlight.SetActive(true);
        if (calendarNormal != null) calendarNormal.SetActive(false);

        if (calendarInteractable != null)
            calendarInteractable.enabled = true;
    }

    public void OnCalendarClicked()
    {
        // Later you'll gate this with narration finished too
        if (!isSolved) return;
        if (nextRoom == null) return;

        nextRoom.Reveal();

        // Camera look at new room
        ForcePlayerLookAtNextRoom();
    }

    private void ForcePlayerLookAtNextRoom()
    {
        if (nextRoomLookTarget == null) return;

        var player = FindObjectOfType<FPSController>();
        if (player == null) return;

        player.ForceLookAt(nextRoomLookTarget.position, lookDuration);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        // Keep counts accurate while editing
        CacheWrongObjects();
    }
#endif
}

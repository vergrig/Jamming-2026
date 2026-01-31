using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class oldRoomManager : MonoBehaviour
{
    [Header("Room Setup")]
    [Tooltip("Optional: assign a root to scan for WrongObjects; if null, scans children of this object.")]
    [SerializeField] private Transform contentsRoot;

    [Header("Progress")]
    [SerializeField] private int totalWrongObjects;
    [SerializeField] private int solvedWrongObjects;

    public UnityEvent onRoomSolved;

    private readonly HashSet<WrongObject> wrongObjects = new HashSet<WrongObject>();

    private void Awake()
    {
        CacheWrongObjects();
    }

    private void CacheWrongObjects()
    {
        wrongObjects.Clear();

        Transform root = contentsRoot != null ? contentsRoot : transform;
        var found = root.GetComponentsInChildren<WrongObject>(includeInactive: true);

        foreach (var wo in found)
            wrongObjects.Add(wo);

        totalWrongObjects = wrongObjects.Count;

        solvedWrongObjects = 0;
        //foreach (var wo in wrongObjects)
        //    if (wo.solved) solvedWrongObjects++;

        // Debug.Log($"Room '{name}': {totalWrongObjects}!");
    }

    public void NotifyWrongObjectSolved(WrongObject wo)
    {
        if (!wrongObjects.Contains(wo)) return;

        solvedWrongObjects++;
        Debug.Log($"Room '{name}': solved {solvedWrongObjects}/{totalWrongObjects}");

        if (solvedWrongObjects >= totalWrongObjects)
        {
            onRoomSolved?.Invoke();
        }
    }


// copied, can delete
#if UNITY_EDITOR
    // Nice for authoring: refresh counts when you change hierarchy in editor
    private void OnValidate()
    {
        // Avoid running in play mode
        if (Application.isPlaying) return;
        CacheWrongObjects();
    }
#endif
}

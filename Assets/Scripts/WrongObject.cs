using UnityEngine;

[RequireComponent(typeof(Interactable))]

// various obsessions that need to be 'fixed'
public class WrongObject : MonoBehaviour
{
    public bool solved { get; private set; }

    private RoomManager room;
    private Interactable interactable;

    private void Awake()
    {
        room = GetComponentInParent<RoomManager>();
        interactable = GetComponent<Interactable>();

        if (room == null)
        {
            Debug.Log($"Weird! {room}");
            // enabled = false;
            return;
        }

        // Ensure interaction marks it solved
        interactable.onInteract.AddListener(OnInteracted);
    }

    private void OnInteracted()
    {
        if (solved) return;
        solved = true;

        room.NotifyWrongObjectSolved(this);
    }
}

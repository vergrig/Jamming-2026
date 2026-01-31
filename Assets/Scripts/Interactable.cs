using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [TextArea] public string prompt = "Interact";

    // different behaviors for different objects; only destroy for now
    public UnityEvent onInteract;

    public void Interact()
    {
        onInteract?.Invoke();
        //gameObject.SetActive(false);
    }
}

using UnityEngine;

public class Interactable : MonoBehaviour
{
    [TextArea]
    public string prompt = "Interact";

    // What happens when the player interacts
    public void Interact()
    {
        // Example: destroy this object
        Destroy(gameObject);
    }
}
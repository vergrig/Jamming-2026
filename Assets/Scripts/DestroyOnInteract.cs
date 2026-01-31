using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class DestroyOnInteract : MonoBehaviour
{
    private void Awake()
    {
        var interactable = GetComponent<Interactable>();
        // "destroy" can be just narrated as 'fix'
        interactable.prompt = "Fix";
        interactable.onInteract.AddListener(DestroySelf);
    }

    public void DestroySelf()
    {
        gameObject.SetActive(false);
    }
}

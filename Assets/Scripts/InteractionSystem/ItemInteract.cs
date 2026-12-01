using UnityEngine;

public class ItemInteract : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("This is an item");
    }
    public string GetPrompt()
    {
        return "";
    }
}

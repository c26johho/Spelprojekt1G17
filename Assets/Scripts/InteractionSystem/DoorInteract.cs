using UnityEngine;

public class DoorInteract : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("This is a door");
    }
    public string GetPrompt()
    {
        return "";
    }
}

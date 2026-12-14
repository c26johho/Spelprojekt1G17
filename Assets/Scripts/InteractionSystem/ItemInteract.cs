using System;
using UnityEngine;

public class ItemInteract : MonoBehaviour, IInteractable
{

    [SerializeField] private GameObject playerObject;
    [SerializeField] private bool playerCanHide;
    
    
    private bool playerNear, playerHidden;
    private EventManager events;
    private void OnEnable()
    {
        events = FindFirstObjectByType<EventManager>();
        if (playerCanHide)
        {
            events.interactPress += HidePlayer;
        }
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }

    private void HidePlayer()
    {
        playerObject.SetActive(playerHidden);
        playerHidden = !playerHidden;
    }
    public void Interact()
    {
        Debug.Log("This is an item");
    }
    public string GetPrompt()
    {
        return "";
    }
}

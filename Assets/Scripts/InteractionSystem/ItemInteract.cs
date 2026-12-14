using System;
using UnityEngine;

public class ItemInteract : MonoBehaviour, IInteractable
{

    [SerializeField] private GameObject playerObject;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private bool playerCanHide;
    public bool playerNear, playerHidden;
    private EventManager events;
    private void OnEnable()
    {
        playerHidden = false;
        events = FindFirstObjectByType<EventManager>();
    }

    private void Start()
    {
        Debug.Log(playerCanHide);
        if (playerCanHide)
        {
            events.interactPress += HidePlayer;
        }
    }

    private void OnDisable()
    {
        events.interactPress -= HidePlayer;
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }

    private void HidePlayer()
    {
        if (playerNear || playerHidden)
        {
            playerObject.SetActive(playerHidden);
            playerHidden = !playerHidden;
            if (playerHidden)
            {
                sprite.color = Color.green;
            }
            else
            {
                sprite.color = Color.white;
            }
        }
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

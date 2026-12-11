using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private EventManager events;
    private bool doorInteract, itemInteract, exitInteract;

    private void OnEnable()
    {
        events = FindAnyObjectByType<EventManager>();
    }

    public void PlayerInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        if (exitInteract)
        {
            events.PublishInteractPressedEvent();
        }
        else if (itemInteract)
        {
            Debug.Log("Item");
        }
        else if (doorInteract)
        {
            Debug.Log("Door");
        }
    }

    public void SetExitInteract(bool b)
    {
        exitInteract = b;
    }
}

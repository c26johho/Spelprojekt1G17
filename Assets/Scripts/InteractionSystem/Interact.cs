using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private EventManager events;

    private void OnEnable()
    {
        events = FindAnyObjectByType<EventManager>();
    }

    public void PlayerInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        events.PublishInteractPressedEvent();
    }

}

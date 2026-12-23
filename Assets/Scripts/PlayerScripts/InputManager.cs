using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private SprintManager sprintManager;
    private List<string> inputs;

    private void Awake()
    {
        inputs = new List<string>();
    }

    public void OnMoveDirectional(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            inputs.Remove(ctx.action.activeControl.name);
            inputs.Add(ctx.action.activeControl.name);
        }
        if (ctx.canceled)
        {
            inputs.Remove(ctx.action.activeControl.name);
        }
    }
    public Vector2 GetDirectionFromList()
    {
        switch (inputs.LastOrDefault())
        {
            case "a" or "leftArrow":
                return new Vector2(-1, 0);
            case "d" or "rightArrow":
                return new Vector2(1, 0);
            case "w" or "upArrow":
                return new Vector2(0, 1);
            case "s" or "downArrow":
                return new Vector2(0, -1);
            default:
                return Vector2.zero;
        }
    }

    public void Sprint(InputAction.CallbackContext context)
    {
        if (sprintManager == null) return;
        if (GetDirectionFromList() != Vector2.zero && !sprintManager.staminaDepleted) 
            sprintManager.isSprinting = true;
        if (context.canceled)
            sprintManager.isSprinting = false;
    }
}

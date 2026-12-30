using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    //[SerializeField] private InputActionAsset inputActionAsset;
    [SerializeField] private SprintManager sprintManager;
    [SerializeField] private CreateDistraction distractionManager;
    private List<string> inputs;
    private void Awake()
    {
        inputs = new List<string>();
        DontDestroyOnLoad(this);
    }

    public void OnMoveDirectional(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            inputs.Remove(context.action.activeControl.name);
            inputs.Add(context.action.activeControl.name);
        }
        if (context.canceled)
        {
            inputs.Remove(context.action.activeControl.name);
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

    public void DistractionUse(InputAction.CallbackContext context)
    {
        bool invalidUse = !context.performed || distractionManager.outOfDistraction ||
                        !distractionManager.GetActiveStatus();
        if (!distractionManager.guideActive && !invalidUse)
        {
            distractionManager.InstantiateGuidePrefab();
        }
        else if (distractionManager.guideActive && !invalidUse)
        {
            distractionManager.InstantiateDistractionPrefab();
        }
    }

    public void CancelDistraction(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        distractionManager.DestroyGuide();
    }
    private void RemapButton(InputAction actionToRebind)
    {
        actionToRebind.Disable();
        InputActionRebindingExtensions.RebindingOperation operation =
            actionToRebind.PerformInteractiveRebinding();
        operation.OnComplete(operation =>
        {
            operation.Dispose();
            actionToRebind.Enable();
        }).Start();
    }

    /*public void RemapSprint()
    {
        Debug.Log("Rebinding Started");
        RemapButton(InputActionReference.Create(
            inputActionAsset.FindAction("Sprint")).action);
    }*/
}

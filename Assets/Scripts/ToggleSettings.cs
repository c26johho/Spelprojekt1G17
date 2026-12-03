using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleSettings : MonoBehaviour
{
    private bool activeState = false;
    public void Toggle(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        gameObject.SetActive(!activeState);
        activeState = !activeState;
    }
}

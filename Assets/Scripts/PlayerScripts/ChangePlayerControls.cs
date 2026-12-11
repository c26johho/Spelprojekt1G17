using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangePlayerControls : MonoBehaviour
{
    [SerializeField] private PlayerInput inputs;
    private bool defaultMap = true;
    private string currentActionMap;

    private void UpdateCurrentActionMap()
    {
        if (defaultMap)
            currentActionMap = "WASD";
        else
        {
            currentActionMap = "ArrowKeys";
        }
    }
    
    public void ChangeInputSystem()
    {
        inputs.SwitchCurrentActionMap(currentActionMap);
    }
}

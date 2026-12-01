using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class EventOnInteract : MonoBehaviour
{
    private PlayerInteract pI;
    private Input input;
    public UnityEvent onInteract;

    private void Awake()
    {
        onInteract.AddListener(OnInteract);
    }

    void OnInteract()
    {
        Debug.Log("Test");
    }
    
}   

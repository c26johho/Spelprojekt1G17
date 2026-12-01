using System;
using UnityEngine;
using UnityEngine.Events;

public class EventOnInteract : MonoBehaviour
{
    private PlayerInteract pI;

    void Awake()
    {
        Input.GetKeyDown("Interact");
    }

    void OnInteract()
    {
    }
}

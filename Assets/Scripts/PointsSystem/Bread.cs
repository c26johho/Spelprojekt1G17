using System;
using UnityEngine;

[RequireComponent(typeof(UnityEventOnTrigger))]
public class Bread : MonoBehaviour
{
    [SerializeField] private BreadType breadType;
    private EventManager events;
    
    private void Start()
    {
        UnityEventOnTrigger trigger = GetComponent<UnityEventOnTrigger>();
        trigger.onTriggerEnter.AddListener(OnTrigger);
        events = FindAnyObjectByType<EventManager>();
    }
    private void OnTrigger()
    {
        events.PublishScoreIncreaseEvent(breadType);
    }
    public BreadType GetBreadType()
    {
        return breadType;
    }
    
}
public enum BreadType
{
    Bread,
    VictoriaPudding,
    LemonTart,
    DoNotTouch
}
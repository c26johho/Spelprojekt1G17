using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class InstantiateOnEvent : MonoBehaviour
{
    public GameObject objectToInstantiate;
    public Transform instantiationTransform;
    [Tooltip("If set to 0 it will 'live' indefinitely until another script destroys it")] public float instanceLifeTime = 0;
    [SerializeField] private float radius;

    private GameObject instance;
    private float timer;
    private void Start()
    {
        // if we haven't filled in a specific position, set instantiationTransform to this GameObjects transform
        if (instantiationTransform == null)
        {
            instantiationTransform = transform;
        }
    }



    //Instantiate the prefab on the given position and rotation when this method is called from a UnityEvent
    public void InstantiatePrefab()
    {
        GameObject folder = GameObject.Find("---Distractions---");
        instance = Instantiate(
            objectToInstantiate,  
            new Vector3(
                Mathf.Floor(instantiationTransform.position.x) + 0.5f,
                Mathf.Floor(instantiationTransform.position.y) + 0.5f), 
            instantiationTransform.rotation);
        instance.transform.SetParent(folder.transform);
        SetInstanceStats();
        // if instanceLifeTime is more than zero, destroy the instance after that much time
        if (instanceLifeTime > 0)
        {
            Destroy(instance, instanceLifeTime);
        }
        
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        InstantiatePrefab();
    }
    private void SetInstanceStats()
    {
        instance.name = "Distraction_" + Time.time;
        instance.tag = "Distraction";
        instance.AddComponent<CircleCollider2D>();
        CircleCollider2D coll = instance.GetComponent<CircleCollider2D>();
        coll.radius = radius;
        coll.isTrigger = true;

        instance.AddComponent<AnyEnemyInRange>();
    }
}

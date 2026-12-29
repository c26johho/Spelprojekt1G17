using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CreateDistraction : MonoBehaviour
{
    [Tooltip("The prefab the instance is instantiated from.")]
    [SerializeField] private GameObject prefabToInstantiate;
    [Tooltip("The transform the instance should be created at. Default the transform of the object creating the instance.")]
    [SerializeField] private Transform instantiationTransform;

    
    [Header("Values")]
    [Tooltip("The rotation of the sprite of the distraction")]
    [SerializeField] private float spriteRotation;
    [Tooltip("If set to 0 it will 'live' indefinitely until another script destroys it")]
    [SerializeField] private float distractionLifeTime = 0;
    [Tooltip("The detection radius for enemies")]
    [SerializeField] private float radius;
    [Tooltip("Cooldown timer for distraction use")]
    [SerializeField] private float cooldownTimer;
    public UnityEvent onDistractionUse;
    private GameObject instance;
    private float timer;
    private GameObject folder;
    private bool outOfDistraction;
    private Quaternion distractionRotation;
    private void Start()
    {
        timer = cooldownTimer;
        if (instantiationTransform == null)
            instantiationTransform = transform;
        if (onDistractionUse.GetPersistentEventCount() != 2)
        {
            Debug.LogWarning("Create Distraction in ---Player---/Body needs to have the ---UI---/CounterCanvas/DistractionCounter/DistractionAmount\ndragged into it with the functions UICounter.AddToCounter(-1) and UICounter.CompareCounter");
        }
    }

    private void Update()
    {
        timer = timer > 0 ? timer -= Time.deltaTime : timer = 0;
    }

    private void InstantiateDistractionPrefab()
    {
        if (timer > 0) return;
        timer = cooldownTimer;
        onDistractionUse.Invoke();
        if (!GameObject.Find("---Distractions---"))
        {
            folder = new GameObject("---Distractions---");
        }
        folder = GameObject.Find("---Distractions---");
        instance = Instantiate(
            prefabToInstantiate,  
            new Vector3(
                Mathf.Floor(instantiationTransform.position.x) + 0.5f,
                Mathf.Floor(instantiationTransform.position.y) + 0.5f), 
            GetRotationOfSprite());
        instance.transform.SetParent(folder.transform);
        SetInstanceStats();
        // if instanceLifeTime is more than zero, destroy the instance after that much time
        if (distractionLifeTime > 0)
        {
            Destroy(instance, distractionLifeTime);
        }
    }
    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.performed || outOfDistraction || !gameObject.activeInHierarchy) return;
        InstantiateDistractionPrefab();
    }
    private void SetInstanceStats()
    {
        instance.name = "Distraction_" + Time.time;
        instance.tag = "Distraction";
        CircleCollider2D coll = instance.GetComponent<CircleCollider2D>();
        coll.radius = radius;
    }

    public void DisableDistraction()
    {
        outOfDistraction = true;
    }

    private Quaternion GetRotationOfSprite()
    {
        return Quaternion.AngleAxis(spriteRotation, Vector3.forward);
    }
}

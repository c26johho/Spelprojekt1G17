using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CreateDistraction : MonoBehaviour
{
    [Tooltip("The prefab that instantiates as the distraction.")]
    [SerializeField] private GameObject distractionPrefab;
    [Tooltip("The prefab that shows the player the range and placement of the distraction.")]
    [SerializeField] private GameObject guidePrefab;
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
    [Tooltip("The range the player can move away from the guide before it disappears.")]
    [SerializeField] private float guideMoveRange;
    public UnityEvent onDistractionUse;
    private GameObject instance;
    private float timer;
    private GameObject folder;
    private Quaternion distractionRotation;
    public bool guideActive { get; set; }

    public bool outOfDistraction { get; private set; }
    public GameObject GetGuidePrefab => guidePrefab;
    public GameObject GetDistractionPrefab => distractionPrefab;

    private void Start()
    {
        SetPrefabStats();
        guideActive = false;
        timer = 0;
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
        if (guideActive)
        {
            if (((Vector2)instance.transform.position - (Vector2)instantiationTransform.position).magnitude >
                guideMoveRange)
            {
                Destroy(instance);
                guideActive = false;
            }
        }
    }

    public void InstantiateDistractionPrefab()
    {
        if (timer > 0) return;
        timer = cooldownTimer;
        Vector3 spawnPosition = instance.transform.position;
        Destroy(instance);
        onDistractionUse.Invoke();
        
        if (!GameObject.Find("---Distractions---"))
        {
            folder = new GameObject("---Distractions---");
        }
        folder = GameObject.Find("---Distractions---");
        instance = Instantiate(
            distractionPrefab,  
            spawnPosition,
            GetRotationOfSprite(),
            folder.transform);
        // if instanceLifeTime is more than zero, destroy the instance after that much time
        if (distractionLifeTime > 0)
        {
            Destroy(instance, distractionLifeTime);
        }
        guideActive = false;
        instance.name = distractionPrefab.name + Time.time;

    }

    public void InstantiateGuidePrefab()
    {
        if (timer > 0) return;
        if (!GameObject.Find("---Distractions---"))
        {
            folder = new GameObject("---Distractions---");
        }
        folder = GameObject.Find("---Distractions---");
        instance = Instantiate(
            guidePrefab,  
            new Vector3(
                Mathf.Floor(instantiationTransform.position.x) + 0.5f,
                Mathf.Floor(instantiationTransform.position.y) + 0.5f), 
            GetRotationOfSprite(), folder.transform);
        guideActive = true;
        instance.name = guidePrefab.name + Time.time;
    }

    public void DestroyGuide()
    {
        if (instance == null || !guideActive) return;
        Destroy(instance);
        guideActive = false;
    }
    public void OnButtonPress(InputAction.CallbackContext context)
    {
        if (!context.performed || outOfDistraction || !instantiationTransform.gameObject.activeInHierarchy) return;
        InstantiateDistractionPrefab();
    }

    private void SetPrefabStats()
    {
        SetDistractionStats();
        SetGuideStats();
    }
    private void SetGuideStats()
    {
        SpriteRenderer[] children = guidePrefab.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer child in children)
        {
            if (child.sortingLayerName == "Default")
            {
                child.transform.localScale = new Vector3(radius * 2, radius * 2);
            }
        }
    }

    private void SetDistractionStats()
    {
        CircleCollider2D coll = distractionPrefab.GetComponent<CircleCollider2D>();
        coll.radius = radius;
    }
    public void DisableDistraction()
    {
        outOfDistraction = true;
    }

    public bool GetActiveStatus()
    {
        return instantiationTransform.gameObject.activeInHierarchy;
    }
    private Quaternion GetRotationOfSprite()
    {
        return Quaternion.AngleAxis(spriteRotation, Vector3.forward);
    }
}

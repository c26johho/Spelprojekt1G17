using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CreateDistraction : MonoBehaviour
{
    [SerializeField] private GameObject prefabToInstantiate;
    [SerializeField] private Transform instantiationTransform;
    [Tooltip("If set to 0 it will 'live' indefinitely until another script destroys it")] 
    [SerializeField] private float distractionLifeTime = 0;
    [SerializeField] private float radius;

    private GameObject instance;
    private float timer;

    private void Start()
    {
        if (instantiationTransform == null)
            instantiationTransform = transform;
    }

    private void InstantiateDistractionPrefab()
    {
        GameObject folder = GameObject.Find("---Distractions---");
        instance = Instantiate(
            prefabToInstantiate,  
            new Vector3(
                Mathf.Floor(instantiationTransform.position.x) + 0.5f,
                Mathf.Floor(instantiationTransform.position.y) + 0.5f), 
            instantiationTransform.rotation);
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
        if (!context.performed) return;
        InstantiateDistractionPrefab();
    }
    private void SetInstanceStats()
    {
        instance.name = "Distraction_" + Time.time;
        instance.tag = "Distraction";
        CircleCollider2D coll = instance.GetComponent<CircleCollider2D>();
        coll.radius = radius;
    }
}

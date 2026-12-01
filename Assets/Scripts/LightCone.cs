using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

public class LightCone : MonoBehaviour
{
    [Header("Values")]
    [Tooltip("The distance the light travels")]
    [SerializeField] private float rayDistance;
    [Tooltip("The field of view angle")] 
    [SerializeField, Range(2f, 360f)] private int angle;
    [Tooltip("More rays = more performance but more accurate light")] 
    [SerializeField, Range(2,250)] private int numberOfRays;

    [Header("Components")] 
    [Tooltip("EnemyMovementHandler handles all movement related actions that the enemy needs")]
    [SerializeField] private EnemyMovementHandler handler;
    [SerializeField] private Light2D lightSource;

    [Header("Layer Mask")]
    [Tooltip("Specify which layers should be able to be seen by the light cone. Multiple layers can be chosen")]
    [SerializeField] private LayerMask collisionMask;

    public float facingDirection { get; private set; }
    private bool canSeePlayer = false;
    private bool isChasing;
    public List<RaycastHit2D> seesPlayer { get; private set; }
    private int seesPlayerAmount;
    public Vector3[] hits { get; private set; }

    public void Awake()
    {
        seesPlayer = new List<RaycastHit2D>();
    }

    void Update()
    {
        UpdateFacingDir();
        if (lightSource != null)
        {
            lightSource.pointLightOuterAngle = angle;
            lightSource.pointLightInnerAngle = angle / 3f;
        }
        isChasing = handler.aiDest.target != null;
        seesPlayer.Clear();
    }
    
    void FixedUpdate()
    {
        RayCastDetection();
    }

    private void RayCastDetection()
    {
        hits = new Vector3[numberOfRays + 1];
        hits[0] = Vector3.zero;
        
        for (int i = 0; i < numberOfRays; i++)
        {
            float rad = (facingDirection + 90 - angle / 2f + angle / (numberOfRays - 1f) * i) * Mathf.Deg2Rad; // + 90 because rays point right by default
            Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            RaycastHit2D ray = Physics2D.Raycast(
                transform.position,
                direction,
                rayDistance,
                collisionMask);
            if (ray.collider != null)
            {
                canSeePlayer = ray.collider.CompareTag("Player");
                if (canSeePlayer)
                {
                    seesPlayer.Add(ray);
                    handler.SetTarget(ray.transform); //TODO: Ta bort och flytta till annat script
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.green);
                }
                else
                {
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.darkOrange);
                }

                hits[i + 1] = ray.point - (Vector2)transform.position;
            }
            else
            {
                Debug.DrawRay(transform.position, direction * rayDistance, Color.red);
                hits[i + 1] = direction * rayDistance;
            }
        }

        seesPlayerAmount = seesPlayer.Count;
    }

    private void UpdateFacingDir()
    {
        if (handler.state == ChaseState.Searching)
        {
            UpdateLightDirection(facingDirection);
            return;
        }
        if (isChasing)
        {
            facingDirection = handler.aiDest.dirToDeg;
        }
        else
        {
            switch (handler.railM.faceDir)
            {
                case FacingDirection.Right:
                    facingDirection = -90;
                    break;
                case FacingDirection.Left:
                    facingDirection = 90;
                    break;
                case FacingDirection.Up:
                    facingDirection = 0;
                    break;
                case FacingDirection.Down:
                    facingDirection = 180;
                    break;
            }
        }

        UpdateLightDirection(facingDirection);
    }

    private void UpdateLightDirection(float dir)
    {
        if (!Mathf.Approximately(lightSource.transform.rotation.z, dir))
        {
            lightSource.transform.rotation = Quaternion.Euler(0,0,dir);
        }
    }
    public void ChangeFacingDirection(float degree)
    {
        facingDirection += degree;
        UpdateLightDirection(facingDirection);
    }

    public int GetSeesPlayerAmount => seesPlayerAmount;
}

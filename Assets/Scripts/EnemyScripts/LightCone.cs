using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightCone : MonoBehaviour
{
    [Header("Values")]
    [Tooltip("The distance the light travels")]
    [SerializeField] private float rayDistance;
    [Tooltip("The field of view angle")] 
    [SerializeField, Range(2f, 360f)] private int angle;
    [Tooltip("More rays = more performance but more accurate light")] 
    [SerializeField, Range(2,250)] private int numberOfRays;
    [Tooltip("The turn speed when moving")] 
    [SerializeField] private float turnSpeed;
    [Tooltip("The turn speed of the light while standing still and searching")]
    [SerializeField] private float searchSpeed;
    
    [Tooltip("The time a player has to be seen before an enemy chases")] 
    [SerializeField] private float timeBeforeChase;

    [Tooltip("Grace time for enemies to find player again after loss of LoS")] 
    [SerializeField] private float graceTime;
    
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
    private bool isTurning;
    private float currentTargetDir;
    private Coroutine turning;
    public float detectionTimer;
    public float graceTimer;
    
    public void Awake()
    {
        seesPlayer = new List<RaycastHit2D>();
        detectionTimer = timeBeforeChase;
    }

    private void Start()
    {
        facingDirection = handler.DirToDeg(handler.railM.GetSetupFacingDir());
        UpdateLightDirection(facingDirection);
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
                    //handler.SetTarget(ray.transform); //TODO: Ta bort och flytta till annat script
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.green);
                }
                else
                {
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.darkOrange);
                }

            }
            else
            {
                Debug.DrawRay(transform.position, direction * rayDistance, Color.red);
            }
        }
        
        seesPlayerAmount = seesPlayer.Count;
        if (seesPlayer.Count != 0)
        {
            detectionTimer -= Time.deltaTime;
        }
        else detectionTimer = timeBeforeChase;
        if (detectionTimer < 0 && !isChasing)
        {
            handler.SetTarget(seesPlayer[0].transform);
        }
    }

    private void TargetPlayer()
    {
        if (seesPlayer.Count != 0)
        {
            detectionTimer -= Time.deltaTime;
        }
        else
        {
            if (graceTimer < 0)
            {
                detectionTimer = timeBeforeChase;
                graceTimer = graceTime;
            }
            else graceTimer -= Time.deltaTime;
        }
        if (detectionTimer < 0 && !isChasing)
        {
            handler.SetTarget(seesPlayer[0].transform);
        }
    }
    private void UpdateFacingDir()
    {
        /*if (handler.state == ChaseState.Searching)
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
            facingDirection = handler.railM.DirToDeg(handler.railM.faceDir);
        }
        UpdateLightDirection(facingDirection);*/
        float railMDeg = handler.DirToDeg(handler.railM.faceDir);
        float aiDestDir = handler.aiDest.dirToDeg;
        if (isChasing)
        {
            if (aiDestDir.CompareTo(currentTargetDir) != 0 &&
                facingDirection.CompareTo(aiDestDir) != 0)
            {
                if (isTurning &&
                    aiDestDir.CompareTo(currentTargetDir) != 0 &&
                    turning != null)
                {
                    StopCoroutine(turning);
                }

                currentTargetDir = aiDestDir;
                turning = StartCoroutine(TurnFacingDirection(aiDestDir, turnSpeed));
                isTurning = true;
            }
        }
        else
        {
            if (facingDirection.CompareTo(railMDeg) != 0 &&
                !isTurning)
            {
                turning = StartCoroutine(TurnFacingDirection(railMDeg, turnSpeed));
                isTurning = true;
            }
        }
    }

    private void UpdateLightDirection(float targetDir)
    {
        if (!Mathf.Approximately(lightSource.transform.rotation.z, targetDir))
        {
            lightSource.transform.rotation = Quaternion.Euler(0,0,targetDir);
        }
    }

    public IEnumerator TurnFacingDirection(float targetDir, float speed)
    {
        if (facingDirection.CompareTo(360) == 0 &&
            targetDir < 180)
        {
            facingDirection = 0;
        }

        float degDiff = facingDirection - targetDir;
        float degToBeTurned = Mathf.Abs(degDiff);
        
        if (degToBeTurned > 180)
            degToBeTurned = 360 - degToBeTurned;
        
        while (degToBeTurned > 0)
        {
            float degTurnedThisFrame = Time.deltaTime * speed;
            ChangeFacingDirection(degTurnedThisFrame, degDiff);
            degToBeTurned -= degTurnedThisFrame;
            yield return null;
        }
        
        facingDirection = targetDir;
        isTurning = false;
    }
    private void ChangeFacingDirection(float degree, float diff, TurnDirection forceTurn = TurnDirection.None)
    {
        if ((diff > 0 && Mathf.Abs(diff) <= 180) ||
            (diff < 0 && Mathf.Abs(diff) > 180))
        {
            facingDirection -= degree; // Right turn
        }
        else
        {
            facingDirection += degree; // Left turn
        }
        facingDirection %= 360f;
        UpdateLightDirection(facingDirection);
    }
    

    public int GetSeesPlayerAmount => seesPlayerAmount;
    public float GetAngle => angle;
    public float GetSearchSpeed => searchSpeed;

    public void StopTurning()
    {
        if (turning == null) return;
        StopCoroutine(turning);
    }

}

public enum TurnDirection
{
    Right,
    Left,
    None
}
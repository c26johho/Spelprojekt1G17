using System;
using System.Collections;
using System.Net;
using Pathfinding;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RailMovement),typeof(AILerp), typeof(AIDestinationSetter))]
public class EnemyMovementHandler : MonoBehaviour
{
    public RailMovement railM { get; private set; }
    public AILerp aiLerp { get; private set; }
    public  AIDestinationSetter aiDest { get; private set; }
    [SerializeField] private LightCone cone;

    public Pathfinding pathfinding;
    public Rail railMovement;
    public ChaseState state { get; private set; }
    public ChaseState inspectorState;
    public FacingDirection facingDirection;
    private float searchTimer;
    private bool isChasing;
    private Coroutine searching, turning;

    public UnityEvent playerSpotted;
    private void Awake()
    {
        railM = GetComponent<RailMovement>();
        aiLerp = GetComponent<AILerp>();
        aiDest = GetComponent<AIDestinationSetter>();
        state = ChaseState.Patrolling;
        aiLerp.enabled = false;
        railM.path = railMovement.path;
    }

    private void Start()
    {
        playerSpotted.AddListener(OnPlayerSpotted);
    }

    private void Update()
    {
        SetSpeeds();
        if (state == ChaseState.Chasing && aiLerp.reachedDestination)
        {
            if (aiDest.target.CompareTag("Player"))
            {
            }
            else
            {
                if (cone.facingDirection % 90 == 0)
                    searching = StartCoroutine(TurnToSearch());
            }
        }
        else if (state == ChaseState.Distracted && aiLerp.reachedDestination && cone.facingDirection % 90 == 0)
        {
            searching = StartCoroutine(TurnToSearch());
        }
        inspectorState = state;
        
    }

    private void FixedUpdate()
    {
        if (aiLerp.enabled)
            if (aiDest.target.CompareTag("Player") && cone.GetSeesPlayerAmount == 0)
            {
                LostLineOfSight();
            }
    }

    private void OnPlayerSpotted()
    {
        isChasing = true;
    }
    
//Start of chasing
    public void SetTarget(Transform newTarget)
    {
        ActivatePathfinding();
        CreateReturnPoint();
        aiDest.target = newTarget;
        if (searching != null)
        {
            StopCoroutine(searching);
            searching = null;
            if (turning != null)
            {
                StopCoroutine(turning);
                turning = null;
            }
        }
        if (newTarget.gameObject.CompareTag("Player"))
        {
            state = ChaseState.Chasing;
            if(!isChasing)
                playerSpotted.Invoke();
        }
        else if (newTarget.gameObject.CompareTag("LastSeen")) { }
        else
        {
            isChasing = false;
        }
        if (newTarget.gameObject.CompareTag("Distraction"))
        {
            state = ChaseState.Distracted;
        }
        if (!newTarget.gameObject.CompareTag("ReturnPoint"))
        {
            aiDest.isReturning = false;
        }
        
    }
    private void CreateReturnPoint()
    {
        if (aiDest.returnPoint != null) return;
        aiDest.returnPoint = new GameObject("ReturnPoint_" + this.gameObject.name);
        aiDest.returnPoint.tag = "ReturnPoint";
        aiDest.returnPoint.transform.SetPositionAndRotation(
            new Vector3(
                Mathf.Floor(transform.position.x) + 0.5f,
                Mathf.Floor(transform.position.y) + 0.5f), 
            transform.rotation);
    }

    private void LostLineOfSight()
    {
        CreateLastSeenPoint();
        SetTarget(aiDest.lastSeen.transform);
    }

    private void CreateLastSeenPoint()
    {
        if (aiDest.lastSeen == null)
        {
            aiDest.lastSeen = new GameObject(aiDest.target.name + "_LastSeenBy_" + gameObject.name);
            aiDest.lastSeen.gameObject.tag = "LastSeen";
        }
        aiDest.lastSeen.transform.SetPositionAndRotation(new Vector3(
            Mathf.Floor(aiDest.target.transform.position.x) + 0.5f,
            Mathf.Floor(aiDest.target.transform.position.y) + 0.5f), aiDest.target.transform.rotation);
    }
// End of chasing  

// Start of searching
    IEnumerator TurnToSearch()
    {
        state = ChaseState.Searching;
        float orgDir = cone.facingDirection;
        float leftTurn = 90f;
        float rightTurn = -180f;
        for (searchTimer = 6f; searchTimer >= 0; searchTimer -= Time.deltaTime)
        {
            if (searchTimer >= 4f)
            {
                yield return null;
            }
            else if (searchTimer < 4f && searchTimer >= 2f)
            {
                if (cone.facingDirection == orgDir)
                {
                    turning = StartCoroutine(cone.TurnFacingDirection(cone.facingDirection + leftTurn, cone.GetSearchSpeed));
                }
                yield return null;
            }
            else
            {
                if (cone.facingDirection == orgDir + leftTurn)
                {
                    turning = StartCoroutine(cone.TurnFacingDirection(cone.facingDirection + rightTurn, cone.GetSearchSpeed  * 2));
                }
                yield return null;

            }
        }
        if (searchTimer <= 0)
        {
            ReturnToPath();
        }
    }

// Start of returning    
    private void ReturnToPath()
    {
        state = ChaseState.Returning;
        aiDest.isReturning = true;
        SetTarget(aiDest.returnPoint.transform);
    }

    private void Returned()
    {
        aiDest.isReturning = false;
        ActivateRailMovement();
        Destroy(aiDest.returnPoint);
        state = ChaseState.Patrolling;
    }
// End of returning
// Start of distracted
    private void ReachedDistraction()
    {
        ReturnToPath();
    }
// Activations    
    private void ActivatePathfinding()
    {
        aiLerp.enabled = true;
        railM.active = false;
        railM.hasReturned = false;
    }
    private void ActivateRailMovement()
    {
        aiLerp.enabled = false;
        railM.active = true;
        railM.hasReturned = true;
    }

    private void SetSpeeds()
    {
        if (railM.active)
        {
            railM.speed = railMovement.speed;
        }
        if (aiDest.isReturning)
        {
            aiLerp.speed = pathfinding.returnSpeed;
        }
        else aiLerp.speed = pathfinding.chaseSpeed;
    }

    public void SetState(ChaseState s)
    {
        state = s;
    }
    public float GetFacingDirection()
    {
        return cone.facingDirection;
    }

    public float GetConeAngle()
    {
        return cone.GetAngle;
    }
    
    public float DirToDeg(FacingDirection dir)
    {
        switch (dir)
        {
            case FacingDirection.Right:
                return 270f;
            case FacingDirection.Left:
                return 90f;
            case FacingDirection.Up:
                return 360f;
            case FacingDirection.Down:
                return 180f;
            default:
                return 360f;
        }
    }
    private FacingDirection GetLerpDir()
    {
        Vector3 direction = aiLerp.velocity.normalized;
        direction = new Vector3(
            Mathf.Round(direction.x),
            Mathf.Round(direction.y),
            direction.z);
        if (direction.x > 0)
        {
            facingDirection = FacingDirection.Right;
        }
        else if (direction.x < 0)
        {
            facingDirection = FacingDirection.Left;
        }
        else if (direction.y > 0)
        {
            facingDirection = FacingDirection.Up;
        }
        else
        {
            facingDirection = FacingDirection.Down;
        }

        return facingDirection;
    }
    public float GetMoveDir()
    {
        if (state == ChaseState.Patrolling)
        {
            return DirToDeg(railM.faceDir); ;
        }
        else if (state == ChaseState.Searching)
        {
            
        }
        else
        {
            return DirToDeg(GetLerpDir());
        }

        return DirToDeg(facingDirection);
    }

    public bool GetIsChasing()
    {
        return isChasing;
    }
    [Serializable]
    public class Pathfinding
    {
        [SerializeField, Min(0)] public float chaseSpeed;
        [SerializeField, Min(0)] public float returnSpeed;
    }

    [Serializable]
    public class Rail
    {
        [Tooltip("The speed which the object moves along the path. Speed recommendations 0-15")]
        [SerializeField, Min(0)] public float speed;
        [Tooltip("The path that the object moves along. Has to be an object with the LineRenderer component.\n" +
                 "Set 'Loop' in the LineRenderer component to make the object move in a closed loop.")]
        [SerializeField] public LineRenderer path;
    }
    
}

public enum ChaseState
{
    Patrolling,
    Chasing,
    Searching,
    Returning,
    Distracted,
}
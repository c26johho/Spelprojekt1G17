using System;
using System.Collections;
using System.Net;
using Pathfinding;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

[RequireComponent(typeof(RailMovement),typeof(AILerp), typeof(AIDestinationSetter))]
public class EnemyMovementHandler : MonoBehaviour
{
    public RailMovement railM { get; private set; }
    public AILerp aiLerp { get; private set; }
    public  AIDestinationSetter aiDest { get; private set; }
    [SerializeField] private LightCone cone;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer idleRenderer;
    [SerializeField] private SpriteRenderer walkRenderer;

    [Header("Late Spawn")]
    [SerializeField] private bool lateSpawn;
    
    public Pathfinding pathfinding;
    public Rail railMovement;
    public Sprites sprites;
    public ChaseState state { get; private set; }
    public ChaseState inspectorState;
    public FacingDirection facingDirection;
    private float searchTimer;
    private bool isChasing;
    private Coroutine searching, turning;
    public UnityEvent playerSpotted;
    public float inspectorDeg;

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
        if (!lateSpawn)
            transform.position = railM.GetVertex(railM.index);
        else LateSpawn();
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
        AnimationUpdate();
        facingDirection = GetFacingDirectionFromDeg(cone.facingDirection);
    }

    private void FixedUpdate()
    {
        if (aiLerp.enabled)
            if (aiDest.target.CompareTag("Player") && cone.GetSeesPlayerAmount == 0)
            {
                LostLineOfSight();
            }
    }

    private void AnimationUpdate()
    {
        animator.SetFloat("velocityX", GetVelocity().x);
        if (GetVelocity().x < 0)
        {
            walkRenderer.flipX = true;
        }
        else walkRenderer.flipX = false;
        animator.SetFloat("velocityY", GetVelocity().y);
        if (GetVelocity().Equals(Vector2.zero))
            animator.SetBool("notMoving", true);
        else animator.SetBool("notMoving", false);
        if (animator.GetBool("notMoving"))
        {
            walkRenderer.enabled = false;
            idleRenderer.enabled = true;
            switch (facingDirection)
            {
                case FacingDirection.Up:
                    idleRenderer.sprite = sprites.upSprite;
                    break;
                case FacingDirection.Down:
                    idleRenderer.sprite = sprites.downSprite;
                    break;
                default :
                    idleRenderer.sprite = sprites.sideSprite;
                    break;
            }

            idleRenderer.flipX = facingDirection == FacingDirection.Left;
        }
        else
        {
            walkRenderer.enabled = true;
            idleRenderer.enabled = false;
        }
    }
    private void OnPlayerSpotted()
    {
        isChasing = true;
    }

    private void LateSpawn()
    {
        PathfindToRail();
        railM.path = railMovement.path;
    }
    private void PathfindToRail()
    {
        ActivatePathfinding();
        CreateReturnPoint(railMovement.path.GetPosition(0));
        ReturnToPath();
    }
    
//Start of chasing
    public void SetTarget(Transform newTarget)
    {
        ActivatePathfinding();
        CreateReturnPoint(transform.position);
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

    private void CreateReturnPoint(Vector2 location)
    {
        if (aiDest.returnPoint != null) return;
        aiDest.returnPoint = new GameObject("ReturnPoint_" + this.gameObject.name);
        aiDest.returnPoint.tag = "ReturnPoint";
        aiDest.returnPoint.transform.SetPositionAndRotation(
            new Vector3(
                Mathf.Floor(location.x) + 0.5f,
                Mathf.Floor(location.y) + 0.5f), 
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
                if (cone.facingDirection.Equals(orgDir))
                {
                    turning = StartCoroutine(cone.TurnFacingDirection(cone.facingDirection + leftTurn, cone.GetSearchSpeed));
                }
                yield return null;
            }
            else
            {
                if (cone.facingDirection.Equals(orgDir + leftTurn))
                {
                    turning = StartCoroutine(cone.TurnFacingDirection(cone.facingDirection + rightTurn, cone.GetSearchSpeed  * 2));
                }
                yield return null;
            }

            facingDirection = GetFacingDirectionFromDeg(cone.facingDirection);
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
    public void ActivatePathfinding()
    {
        aiLerp.enabled = true;
        railM.active = false;
        railM.hasReturned = false;
    }
    public void ActivateRailMovement()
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
    private Vector2 GetMoveDir()
    {
        if (state == ChaseState.Patrolling)
        {
            return railM.direction;
        }
        else
        {
            GetLerpDir();
            switch (facingDirection)
            {
                case FacingDirection.Right:
                    return new Vector2(1, 0);
                case FacingDirection.Left:
                    return new Vector2(-1, 0);
                case FacingDirection.Up:
                    return new Vector2(0, 1);
                case FacingDirection.Down:
                    return new Vector2(0, -1);
                default:
                    return new Vector2(0, 0);
            }
        }
    }

    private FacingDirection GetFacingDirectionFromDeg(float deg)
    {
        this.inspectorDeg = deg;
        deg %= 360;
        if (deg < 45 && deg > 315)
        {
            return FacingDirection.Up;
        }

        if (deg >= 45 && deg <= 135)
        {
            return FacingDirection.Left;
        }

        if (deg > 135 && deg < 215)
        {
            return FacingDirection.Down;
        }

        return FacingDirection.Right;
    }
    public bool GetIsChasing()
    {
        return isChasing;
    }

    private Vector2 GetVelocity()
    {
        if (state == ChaseState.Searching)
            return Vector2.zero;
        if (state == ChaseState.Patrolling)
        {
            return GetMoveDir() * railMovement.speed;
        }

        if (state == ChaseState.Returning)
        {
            return GetMoveDir() * pathfinding.returnSpeed;
        }
        return GetMoveDir() * pathfinding.chaseSpeed;
        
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

    [Serializable]
    public class Sprites
    {
        [SerializeField] public Sprite upSprite;
        [SerializeField] public Sprite downSprite;
        [SerializeField] public Sprite sideSprite;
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
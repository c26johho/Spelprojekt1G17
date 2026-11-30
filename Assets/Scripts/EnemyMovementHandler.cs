using System;
using System.Collections.Generic;
using Pathfinding;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor.VersionControl;
using UnityEngine;

[RequireComponent(typeof(RailMovement),typeof(AILerp), typeof(AIDestinationSetter))]
public class EnemyMovementHandler : MonoBehaviour
{
    public RailMovement railM { get; private set; }
    public AILerp aiLerp { get; private set; }
    public  AIDestinationSetter aiDest { get; private set; }
    [SerializeField] private LightCone cone;

    public Pathfinding pathfinding;
    public Rail railMovement;
    private ChaseState state;
    
    private void Awake()
    {
        railM = GetComponent<RailMovement>();
        aiLerp = GetComponent<AILerp>();
        aiDest = GetComponent<AIDestinationSetter>();
        state = ChaseState.Patrolling;
        aiLerp.enabled = false;
        railM.path = railMovement.path;
    }

    private void Update()
    {
        SetSpeeds();
        
    }

    private void FixedUpdate()
    {
        if (aiLerp.enabled)
            if (aiDest.target.CompareTag("Player") && cone.seesPlayer.Count == 0)
            {
                LostLineOfSight();
            }

        if (state == ChaseState.Chasing && aiLerp.reachedDestination)
        {
            if (aiDest.target.CompareTag("Player"))
            {
                Debug.Log("Player caught");
            }
            else
            {
                TurnToSearch();
            }
        }
        
    }
//Start of chasing
    public void SetTarget(Transform newTarget)
    {
        ActivatePathfinding();
        CreateReturnPoint();
        aiDest.target = newTarget;
        state = ChaseState.Chasing;
    }
    private void CreateReturnPoint()
    {
        if (aiDest.returnPoint != null) return;
        aiDest.returnPoint = new GameObject("ReturnPoint_" + this.gameObject.name);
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
        }
        aiDest.lastSeen.transform.SetPositionAndRotation(new Vector3(
            Mathf.Floor(aiDest.target.transform.position.x) + 0.5f,
            Mathf.Floor(aiDest.target.transform.position.y) + 0.5f), aiDest.target.transform.rotation);
    }
// End of chasing  

// Start of searching
    private void TurnToSearch()
    {
        Debug.Log("Searching...");
    }

// Start of returning    
    public void ReturnToPath()
    {
        aiDest.isReturning = true;
        SetTarget(aiDest.returnPoint.transform);
    }

    public void Returned()
    {
        aiDest.isReturning = false;
        ActivateRailMovement();
        Destroy(aiDest.returnPoint);
    }
// End of returning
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
}
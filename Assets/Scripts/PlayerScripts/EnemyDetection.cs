using System;
using System.Collections.Generic;
using UnityEngine;

//TODO: Filtrera vilka fiender som är inom en viss range. Kör raycasts för de och avgör om rayens avstånd är under en viss gräns
// isåfall sätt target på spelaren

[RequireComponent(typeof(FourDirTopDown))]
public class EnemyDetection : MonoBehaviour
{
    [SerializeField, Min(0f)] private float maxRayDistance;
    [SerializeField, Min(0f)] private float defaultDetectionRange;
    [SerializeField, Min(0f)] private float sprintingDetectionRange;
    [SerializeField] private LayerMask layerMask;

    private FourDirTopDown playerMovement;
    private Dictionary<GameObject, EnemyMovementHandler> enemies;
    private List<KeyValuePair<GameObject, EnemyMovementHandler>> enemiesInRange;
    public float faceDir = 0;
    public float rayDeg = 0;
    private float detectionRange;

    private void OnEnable()
    {
        playerMovement = GetComponent<FourDirTopDown>();
    }

    private void Start()
    {
        enemiesInRange = new List<KeyValuePair<GameObject, EnemyMovementHandler>>();
        enemies = new Dictionary<GameObject, EnemyMovementHandler>();
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            EnemyMovementHandler movementHandler = enemy.GetComponent<EnemyMovementHandler>();
            if (movementHandler != null)
                enemies.Add(enemy, movementHandler);
        }
        
    }

    private void Update()
    {
        CheckEnemyDistances();
        Rays();
    }

    private void Rays()
    {
        detectionRange = playerMovement.isSprinting ? sprintingDetectionRange : defaultDetectionRange;
        
        foreach (KeyValuePair<GameObject, EnemyMovementHandler> enemy in enemiesInRange)
        {
            RaycastHit2D ray = Physics2D.Raycast(
                transform.position,
                enemy.Key.transform.position - transform.position,
                maxRayDistance,
                layerMask);

            if (ray.collider != null)
            {
                if ((enemy.Key.transform.position - transform.position).magnitude <= detectionRange &&
                    ray.collider.CompareTag("Enemy"))
                {
                    enemy.Value.SetTarget(transform);
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.red);
                }
                else 
                    Debug.DrawRay(transform.position, ray.point - (Vector2)transform.position, Color.blue);

            }
            
            
            
            /*faceDir = enemy.Value.GetFacingDirection();
            float coneAngleDiv2 = enemy.Value.GetConeAngle() / 2f;
            rayDeg = Mathf.Atan(
                (enemy.Value.transform.position.y - transform.position.y) /
                (enemy.Value.transform.position.x - transform.position.x)
                ) * Mathf.Rad2Deg;
            if (faceDir + rayDeg >= faceDir + coneAngleDiv2 &&
                faceDir - rayDeg <= faceDir - coneAngleDiv2)
            {
                if ((enemy.Key.transform.position - transform.position).magnitude <= detectionRange)
                    Debug.DrawRay(transform.position, 
                        enemy.Key.transform.position - transform.position,
                        Color.forestGreen);
                else
                    Debug.DrawRay(transform.position, 
                        enemy.Key.transform.position - transform.position,
                        Color.darkOrange);
            }
            else
            {
                Debug.DrawRay(transform.position,
                    enemy.Key.transform.position - transform.position,
                    Color.mediumVioletRed);
            }*/
        }
    }

    private void CheckEnemyDistances()
    {
        foreach (KeyValuePair<GameObject, EnemyMovementHandler>enemy in enemies)
        {
            if ((enemy.Key.transform.position - transform.position).magnitude < maxRayDistance)
            {
                enemiesInRange.Add(enemy);
            }
            else
            {
                if (enemiesInRange.Contains(enemy))
                    enemiesInRange.Remove(enemy);
            }
        }
    }
}

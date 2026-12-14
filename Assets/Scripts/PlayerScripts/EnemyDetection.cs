using System;
using System.Collections.Generic;
using UnityEngine;

//TODO: Filtrera vilka fiender som är inom en viss range. Kör raycasts för de och avgör om rayens avstånd är under en viss gräns
// isåfall sätt target på spelaren


public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private float maxRayDistance;
    [SerializeField] private float detectionRange;
    [SerializeField] private LayerMask layerMask;
    
    private Dictionary<GameObject, EnemyMovementHandler> enemies;
    private List<KeyValuePair<GameObject, EnemyMovementHandler>> enemiesInRange;
    public float faceDir;
    public float rayDeg;
    private void Start()
    {
        enemiesInRange = new List<KeyValuePair<GameObject, EnemyMovementHandler>>();
        enemies = new Dictionary<GameObject, EnemyMovementHandler>();
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            enemies.Add(enemy, enemy.GetComponent<EnemyMovementHandler>());
        }

        Debug.Log(enemies);
    }

    private void Update()
    {
        CheckEnemyDistances();
        Rays();
    }

    private void Rays()
    {
        RaycastHit2D[] rays;
        foreach (KeyValuePair<GameObject, EnemyMovementHandler> enemy in enemiesInRange)
        {
            RaycastHit2D ray = Physics2D.Raycast(
                transform.position,
                enemy.Key.transform.position - transform.position,
                maxRayDistance,
                layerMask);
            faceDir = enemy.Value.GetFacingDirection();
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
            }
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

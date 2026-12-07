using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    private Dictionary<GameObject, EnemyMovementHandler> enemies;
    private void Start()
    {
        enemies = new Dictionary<GameObject, EnemyMovementHandler>();
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            enemies.Add(enemy, enemy.GetComponent<EnemyMovementHandler>());
        }

        Debug.Log(enemies);
    }

    private void Update()
    {
        Rays();
    }

    private void Rays()
    {
        RaycastHit2D[] rays;
        foreach (KeyValuePair<GameObject, EnemyMovementHandler> enemy in enemies)
        {
            RaycastHit2D ray = Physics2D.Raycast(
                transform.position,
                enemy.Key.transform.position - transform.position);
            float faceDir = enemy.Value.GetFacingDirection();
            float coneAngleDiv2 = enemy.Value.GetConeAngle() / 2f;
            float rayDeg = Mathf.Atan(
                (enemy.Value.transform.position.y - transform.position.y) /
                (enemy.Value.transform.position.x - transform.position.x)
                ) * Mathf.Rad2Deg;
            if (faceDir + rayDeg < faceDir + coneAngleDiv2 ||
                faceDir - rayDeg > faceDir - coneAngleDiv2)
            {
                Debug.DrawRay(transform.position, 
                    enemy.Key.transform.position - transform.position,
                    Color.forestGreen);
            }
            else
            {
                Debug.DrawRay(transform.position,
                    enemy.Key.transform.position - transform.position,
                    Color.mediumVioletRed);
            }
        }
    }
}

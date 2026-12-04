using System;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    private GameObject[] enemies;
    private void Start()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    private void Update()
    {
        Rays();
    }

    private void Rays()
    {
        RaycastHit2D[] rays;
        foreach (GameObject enemy in enemies)
        {
            RaycastHit2D ray = Physics2D.Raycast(
                transform.position,
                enemy.transform.position - transform.position);
            Debug.DrawRay(transform.position, enemy.transform.position - transform.position, Color.teal);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnyEnemyInRange : MonoBehaviour
{
    private string tagToActivate => "Enemy";
    public UnityEvent e;

    private void Start()
    {
        CircleCollider2D coll = GetComponent<CircleCollider2D>();
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            coll.radius);
        
        foreach (Collider2D enemy in enemies)
        {
            DistractEnemy(enemy);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DistractEnemy(other);
    }

    private void DistractEnemy(Collider2D other)
    {
        if (!other.CompareTag(tagToActivate)) return;
        EnemyMovementHandler handler =
            other.GetComponent<EnemyMovementHandler>();
        if (handler != null)
            handler.SetTarget(transform);
    }
}

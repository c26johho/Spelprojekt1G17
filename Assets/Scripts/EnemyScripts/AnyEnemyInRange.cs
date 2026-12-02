using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class AnyEnemyInRange : MonoBehaviour
{
    private string tagToActivate => "Enemy";
    [SerializeField] private float timer;
    private CircleCollider2D coll;
    private bool isTriggered;
    private void Start()
    {
        coll = GetComponent<CircleCollider2D>();
        coll.enabled = false;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(!coll.enabled)
            if (timer <= 0 && !isTriggered)
            {
                isTriggered = true;
                StartCoroutine(EnableCollider());
            }
    }

    IEnumerator EnableCollider()
    {
        for (int i = 0; i <= 5; i++)
        {
            if (i == 0)
            {
                coll.enabled = true;
                Collider2D[] enemies = Physics2D.OverlapCircleAll(
                    transform.position,
                    coll.radius);
                SpriteRenderer sRender = GetComponent<SpriteRenderer>();
                sRender.enabled = false;

                foreach (Collider2D enemy in enemies)
                {
                    DistractEnemy(enemy);
                }

                yield return null;
            }
            else if (i > 0 && i < 5)
            {
                yield return null;
            }
            else
            {
                coll.enabled = false;
                yield return null;
            }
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

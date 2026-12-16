using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class OnScreenTimer : MonoBehaviour
{
    [Header("Level Timer")]
    [SerializeField] private int timer;
    
    [Header("Late Spawn Enemies")]
    [SerializeField] private List<EnemyMovementHandler> enemies;
    [SerializeField] private List<LineRenderer> paths;
    private TextMeshProUGUI text;
    private float internalTimer;
    private bool timeRemaining = true;
    private bool enemiesSpawned;
    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.SetText(timer.ToString());
        internalTimer = timer;
    }

    private void Update()
    {
        if (internalTimer <= 0)
        {
            timeRemaining = false;
            text.SetText("Out of time...");
        }
        if (timeRemaining)
        {
            internalTimer -= Time.deltaTime;
            text.SetText(Mathf.CeilToInt(internalTimer).ToString());
        }
        else
        {
            if (!enemiesSpawned)
            {
                StartCoroutine(SpawnNewEnemies());
            }
        }
        
        
        
    }

    IEnumerator SpawnNewEnemies()
    {
        for (int i = 0; i < enemies.Count || i < paths.Count; i++)
        {
            EnemyMovementHandler enemy = enemies[i];
            LineRenderer path = paths[i];
            enemy.gameObject.SetActive(true);
            enemy.railMovement.path = path;
            yield return new WaitForSeconds(2f);
        }

        enemiesSpawned = true;
    }
}

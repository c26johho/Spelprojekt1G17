using System;
using System.Collections.Generic;
using System.Linq;
using Pathfinding;
using UnityEngine;

public class HideInItem : MonoBehaviour
{

    [SerializeField] private GameObject playerObject;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private TMPro.TextMeshProUGUI textObject;
    [SerializeField] private bool playerCanHide;
    
    public bool playerNear, playerHidden, enemySeesPlayer;
    private EventManager events;
    private List<AIDestinationSetter> enemies;
    private void OnEnable()
    {
        if (playerObject == null)
        {
            Debug.LogError("'Body' in ---Player--- needs to be inserted into each HideableObject");
        }
        enemies = new List<AIDestinationSetter>();
        playerHidden = false;
        events = FindFirstObjectByType<EventManager>();
        enemies = GameObject.Find("---Enemies---")
            .GetComponentsInChildren<AIDestinationSetter>()
            .ToList();
    }

    private void Start()
    {
        if (playerCanHide)
        {
            events.interactPress += HidePlayer;
        }
    }

    private void Update()
    {
        if (playerNear)
        {
            
            foreach (var enemyDest in enemies)
            {
                if (enemyDest.target != null &&
                    enemyDest.target.CompareTag("Player"))
                {
                    enemySeesPlayer = true;
                }
            }
        }

        ShowText();
    }

    private void OnDisable()
    {
        events.interactPress -= HidePlayer;
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }

    private void HidePlayer()
    {
        if ( !enemySeesPlayer && (playerNear || playerHidden))
        {
            playerObject.SetActive(playerHidden);
            playerHidden = !playerHidden;
            if (playerHidden)
            {
                sprite.color = Color.green;
            }
            else
            {
                sprite.color = Color.white;
                textObject.text = GetPrompt();
            }
        }
    }
    private string GetPrompt()
    {
        if (!playerHidden)
            return enemySeesPlayer ? "Unavailable, player is spotted!" : "Press [E] to Hide";
        return "Press [E] to Leave";
    }

    private void ShowText()
    {
        textObject.gameObject.SetActive(playerNear || playerHidden);
        textObject.text = playerNear || playerHidden ? GetPrompt() : "";
    }
}

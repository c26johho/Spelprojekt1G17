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
    [SerializeField] private List<Sprite> sprites;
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
        UpdateSprite();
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
                UpdateSprite();
            }
            else
            {
                UpdateSprite();
            }
        }
    }

    private void UpdateSprite()
    {
        switch (playerHidden)
        {
            case true :
                sprite.sprite = sprites[1];
                break;
            default:
                sprite.sprite = sprites[0];
                break;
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

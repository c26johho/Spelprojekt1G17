using System;
using UnityEngine;

public class ExitLevel: MonoBehaviour
{
    private Interact playerInteract;
    [Tooltip("Import SceneChangeHandler object")]
    [SerializeField] private SceneChangeHandler sceneChangeHandler;
    [SerializeField] private TMPro.TextMeshProUGUI textObject;
    [Header("SET TRUE IF FINAL LEVEL")]
    [Tooltip("If true the next scene will depend on the total score collected")]
    [SerializeField] private bool finalLevel;
    [Header("DO NOT WRITE IF FINAL LEVEL = TRUE")]
    [Tooltip("Write the name of the next scene")]
    [SerializeField] private string nextSceneName;
    private EventManager events;
    private bool playerNear, exitAvailable;
    
    private void OnEnable()
    {
        events = FindFirstObjectByType<EventManager>();
        events.interactPress += LeaveLevel;
        playerInteract = FindFirstObjectByType<Interact>();
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }

    private void LeaveLevel()
    {
        if (playerNear)
        {
            if (exitAvailable)
            {
                if (!finalLevel)
                    sceneChangeHandler.ChangeSceneAndSaveScore(nextSceneName);
                else sceneChangeHandler.EndingSceneChange();
            }
            
        }
    }

    private void Update()
    {
        ShowText();
    }

    private string GetPrompt()
    {
        if (playerNear)
        {
            return exitAvailable ? "Press [E] to Leave" : "Collect at least 1 Bread before leaving";
        }

        return "";
    }

    private void ShowText()
    {
        textObject.gameObject.SetActive(playerNear);
        textObject.text = playerNear ? GetPrompt() : "";
    }

    public void MakeExitAvailable(bool b)
    {
        exitAvailable = b;
    }
}

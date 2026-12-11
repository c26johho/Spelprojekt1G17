using System;
using UnityEngine;

public class ExitLevel: MonoBehaviour
{
    private Interact playerInteract;
    [Tooltip("Import SceneChangeHandler object")]
    [SerializeField] private SceneChangeHandler sceneChangeHandler;
    [Header("SET TRUE IF FINAL LEVEL")]
    [Tooltip("If true the next scene will depend on the total score collected")]
    [SerializeField] private bool finalLevel;
    [Header("DO NOT WRITE IF FINAL LEVEL = TRUE")]
    [Tooltip("Write the name of the next scene")]
    [SerializeField] private string nextSceneName;
    private EventManager events;
    private bool playerNear;
    
    private void OnEnable()
    {
        events = FindFirstObjectByType<EventManager>();
        events.interactPress += LeaveLevel;
        playerInteract = FindFirstObjectByType<Interact>();
        playerInteract.SetExitInteract(true);
    }

    private void Update()
    {
        events.CheckInteractPressedEvent();
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }

    private void LeaveLevel()
    {
        if (playerNear)
        {
            if (!finalLevel)
                sceneChangeHandler.ChangeSceneAndSaveScore(nextSceneName);
            else Ending();
        }
    }

    private void Ending()
    {
        if (playerNear)
            sceneChangeHandler.EndingSceneChange();
    }
}

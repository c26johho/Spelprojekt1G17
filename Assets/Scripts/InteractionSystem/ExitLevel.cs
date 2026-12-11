using System;
using UnityEngine;

public class ExitLevel: MonoBehaviour
{
    private Interact playerInteract;
    [SerializeField] private SceneChangeHandler sceneChangeHandler;
    [SerializeField] private string nextSceneName;
    private EventManager events;
    public bool playerNear;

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

    public void LeaveLevel()
    {
        if (playerNear)
            sceneChangeHandler.ChangeSceneAndSaveScore(nextSceneName);
    }

    public void Ending()
    {
        if (playerNear)
            sceneChangeHandler.EndingSceneChange();
    }
}

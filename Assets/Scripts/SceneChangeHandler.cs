using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// This component can be used to access methods for changing the scene, and quitting the game

// It can be used together with UnityEventOnTrigger, or UI-button-events, to decide when a scene should be changed or the game should be closed

public class SceneChangeHandler : MonoBehaviour
{
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
    }

    public void ChangeSceneAndSaveScore(string sceneName)
    {
        EventManager events = FindAnyObjectByType<EventManager>();
        events.PublishSaveScoreEvent();
        ChangeScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

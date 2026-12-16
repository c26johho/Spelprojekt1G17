using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// This component can be used to access methods for changing the scene, and quitting the game

// It can be used together with UnityEventOnTrigger, or UI-button-events, to decide when a scene should be changed or the game should be closed

public class SceneChangeHandler : MonoBehaviour
{
    
    [SerializeField] private PointsSystem pointsSystem;
    [SerializeField] private LastScene lastSceneHolder;
    private EventManager events;
    
    
    private void OnEnable()
    {
        events = FindAnyObjectByType<EventManager>();
        events.sceneChange += SaveSceneName;
    }

    private void Start()
    {
        Debug.Log("LastScene: " + lastSceneHolder);
        Debug.Log("PointsSystem: " + pointsSystem);
        Debug.Log("GameObject Scene: " + gameObject.scene.name);
        lastSceneHolder.currentScene = this.gameObject.scene.name;
    }

    private void OnDisable()
    {
        events.sceneChange -= SaveSceneName;
    }

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        events.PublishSceneChangeEvent();
    }
    public void ChangeSceneAndSaveScore(string sceneName)
    {
        events.PublishSaveScoreEvent();
        ChangeScene(sceneName);
    }

    public void ChangeToLatestScene()
    {
        ChangeScene(lastSceneHolder.lastScene);
    }
    public void EndingSceneChange()
    {
        pointsSystem.SaveScore();
        if (pointsSystem.pointTotal < pointsSystem.getThreshold)
        {
            ChangeScene("JohanUnderThreshold");
        }
        else
        {
            ChangeScene("JohanOverThreshold");
        }
        pointsSystem.ResetTotal();
    }
    private void SaveSceneName()
    {
        lastSceneHolder.lastScene = gameObject.scene.name;
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}

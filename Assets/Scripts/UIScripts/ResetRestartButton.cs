using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetRestartButton : MonoBehaviour
{
    [SerializeField] private LastScene lastScene;
    
    private SceneChangeHandler handler;

    private void Start()
    {
        handler = FindAnyObjectByType<SceneChangeHandler>();
    }
    
    public void RestartLevel()
    {
        handler.ChangeScene(lastScene.currentScene);
    }
}

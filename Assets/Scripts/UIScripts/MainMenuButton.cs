using System;
using UnityEngine;

public class MainMenuButton : MonoBehaviour
{
    [SerializeField] private PointsSystem pointsSystem;

    private SceneChangeHandler handler;

    private void Start()
    {
        handler = FindAnyObjectByType<SceneChangeHandler>();
    }

    
    public void QuitToMenu()
    {
        pointsSystem.ResetTotal();
        handler.ChangeScene("MainMenu");
    }
}

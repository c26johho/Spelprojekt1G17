using UnityEngine;

public class ResetRestartButton : MonoBehaviour
{
    [SerializeField] private LastScene lastScene;
    
    private SceneChangeHandler handler;

    public void RestartLevel()
    {
        handler.ChangeScene(lastScene.currentScene);
    }

    public void QuitToMenu()
    {
        handler.ChangeScene("MainMenu");
    }
}

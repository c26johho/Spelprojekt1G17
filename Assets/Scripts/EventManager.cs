using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private BreadType scoreIncrease = BreadType.DoNotTouch;
    private bool shouldSave = false;
    private bool sceneChanged, interactPressed;
    public event ScoreIncreaseEvent increaseScore;
    public event SaveScoreEvent saveScore;
    public event SceneChangeEvent sceneChange;
    public event InteractPressedEvent interactPress;
    public event Action hidingEvent;
    public void PublishScoreIncreaseEvent(BreadType bread) => scoreIncrease = bread;
    public void PublishSaveScoreEvent() => shouldSave = true;
    public void PublishSceneChangeEvent() => sceneChanged = true;
    public void PublishInteractPressedEvent() => interactPressed = true;
    public void PublishHidingEvent() => hidingEvent?.Invoke();
    
    private void CheckScoreIncreaseEvent()
    {
        if (scoreIncrease != BreadType.DoNotTouch)
        {
            increaseScore?.Invoke(scoreIncrease);
            scoreIncrease = BreadType.DoNotTouch;
        }
    }
    private void CheckSaveScoreEvent()
    {
        if (shouldSave)
        {
            saveScore?.Invoke();
            shouldSave = false;
        }
    }

    private void CheckSceneChangeEvent()
    {
        if (sceneChanged)
        {
            sceneChange?.Invoke();
            sceneChanged = false;
        }
    }

    private void CheckInteractPressedEvent()
    {
        if (interactPressed)
        {
            interactPress?.Invoke();
            interactPressed = false;
        }
    }

    private void CheckAllEvents()
    {
        CheckScoreIncreaseEvent();
        CheckInteractPressedEvent();
        CheckSaveScoreEvent();
        CheckSceneChangeEvent();
    }

    private void Update()
    {
        CheckAllEvents();
    }
}
public delegate void ScoreIncreaseEvent(BreadType bread);
public delegate void SaveScoreEvent();
public delegate void SceneChangeEvent();
public delegate void InteractPressedEvent();
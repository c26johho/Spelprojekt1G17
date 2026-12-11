using UnityEngine;

public class EventManager : MonoBehaviour
{
    private BreadType scoreIncrease = BreadType.DoNotTouch;
    private bool shouldSave = false;
    private bool sceneChanged, interactPressed, counterIncreased;
    public event ScoreIncreaseEvent increaseScore;
    public event SaveScoreEvent saveScore;
    public event SceneChangeEvent sceneChange;
    public event InteractPressedEvent interactPress;
    public event CounterIncreaseEvent counterIncrease;
    public void PublishScoreIncreaseEvent(BreadType bread) => scoreIncrease = bread;
    public void PublishSaveScoreEvent() => shouldSave = true;
    public void PublishSceneChangeEvent() => sceneChanged = true;
    public void PublishInteractPressedEvent() => interactPressed = true;
    public void PublishCounterIncreaseEvent() => counterIncreased = true;
    
    public void CheckScoreIncreaseEvent()
    {
        if (scoreIncrease != BreadType.DoNotTouch)
        {
            increaseScore?.Invoke(scoreIncrease);
            scoreIncrease = BreadType.DoNotTouch;
        }
    }
    public void CheckSaveScoreEvent()
    {
        if (shouldSave)
        {
            saveScore?.Invoke();
            shouldSave = false;
        }
    }

    public void CheckSceneChangeEvent()
    {
        if (sceneChanged)
        {
            sceneChange?.Invoke();
            sceneChanged = false;
        }
    }

    public void CheckInteractPressedEvent()
    {
        if (interactPressed)
        {
            interactPress?.Invoke();
            interactPressed = false;
        }
    }
    public void CheckCounterIncreaseEvent()
    {
        if (counterIncreased)
        {
            counterIncrease?.Invoke();
            counterIncreased = false;
        }
    }
}
public delegate void ScoreIncreaseEvent(BreadType bread);
public delegate void SaveScoreEvent();
public delegate void SceneChangeEvent();
public delegate void InteractPressedEvent();
public delegate void CounterIncreaseEvent();
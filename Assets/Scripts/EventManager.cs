using UnityEngine;

public class EventManager : MonoBehaviour
{
    private BreadType scoreIncrease = BreadType.DoNotTouch;
    
    public event ScoreIncreaseEvent increaseScore;

    public void PublishScoreIncreaseEvent(BreadType bread) => scoreIncrease = bread;
    public void CheckScoreIncreaseEvent()
    {
        if (scoreIncrease != BreadType.DoNotTouch)
        {
            increaseScore?.Invoke(scoreIncrease);
            scoreIncrease = BreadType.DoNotTouch;
        }
    }
}
public delegate void ScoreIncreaseEvent(BreadType bread);

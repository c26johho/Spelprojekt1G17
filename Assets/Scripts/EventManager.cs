using UnityEngine;

public class EventManager : MonoBehaviour
{
    private BreadType scoreIncrease = BreadType.DoNotTouch;
    
    public event ScoreIncreaseEvent increaseScore;

    public void PublishScoreIncrease(BreadType bread)
    {
        if (scoreIncrease != BreadType.DoNotTouch)
        {
            increaseScore?.Invoke(bread);
            scoreIncrease = BreadType.DoNotTouch;
        }
    }
}
public delegate void ScoreIncreaseEvent(BreadType bread);

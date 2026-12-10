using System;
using TMPro;
using UnityEngine;

[CreateAssetMenu]
public class PointsSystem : ScriptableObject
{
 
    [Tooltip("Threshold for good/bad ending")]
    [SerializeField] private int threshold;
    [Tooltip("Scene Change Handler object needed to track points between level changes.")]
    public BreadTypes breadTypes;

    public int pointTotal;
    public int getThreshold => threshold;
    public int currentLevelPoints { get; private set; }
    [Serializable]
    public class BreadTypes
    {
        [SerializeField] public int bread;
        [SerializeField] public int victorianPudding;
        [SerializeField] public int lemonTart;
    }

    public void GetIncreaseAmount(BreadType bread)
    {
        switch (bread)
        {
            case BreadType.Bread:
                AddToScore(breadTypes.bread);
                break;
            case BreadType.VictoriaPudding:
                AddToScore(breadTypes.victorianPudding);
                break;
            case BreadType.LemonTart:
                AddToScore(breadTypes.lemonTart);
                break;
        }
    }
    private void AddToScore(int amount)
    {
        currentLevelPoints += amount;
    }

    public void SaveScore()
    {
        pointTotal += currentLevelPoints;
    }

    public void ResetCurrent()
    {
        currentLevelPoints = 0;
    }

    public void ResetTotal()
    {
        ResetCurrent();
        pointTotal = 0;
    }
    
}

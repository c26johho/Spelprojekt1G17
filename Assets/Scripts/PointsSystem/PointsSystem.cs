using System;
using TMPro;
using UnityEngine;

[CreateAssetMenu]
public class PointsSystem : ScriptableObject
{
    [Tooltip("The text object the points should be displayed at")]
    [SerializeField] private TextMeshProUGUI textObject;
    [Tooltip("Threshold for good/bad ending")]
    [SerializeField] private int threshold;

    public BreadTypes breadTypes;
    private EventManager events;
    private int pointTotal;
    
    [Serializable]
    public class BreadTypes
    {
        [SerializeField] public int bread;
        [SerializeField] public int victorianPudding;
        [SerializeField] public int lemonTart;
    }

    private void OnEnable()
    {
        
    }

    private void Start()
    {
        events = FindAnyObjectByType<EventManager>();
        events.increaseScore += GetIncreaseAmount;
        textObject.text = "0";
    }

    private void Update()
    {
        events.CheckScoreIncreaseEvent();
    }

    private void GetIncreaseAmount(BreadType bread)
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
        pointTotal += amount;
        textObject.text = pointTotal.ToString();
    }
}

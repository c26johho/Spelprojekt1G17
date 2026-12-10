using System;
using TMPro;
using UnityEngine;

public class PointsTracker : MonoBehaviour
{
    [Tooltip("The text object the points should be displayed at")]
    [SerializeField] private TextMeshProUGUI textObject;
    [SerializeField] private PointsSystem points;
    private EventManager events;

    private void Awake()
    {
        points.ResetCurrent();
    }

    private void OnEnable()
    {
        events = FindAnyObjectByType<EventManager>();
        events.increaseScore += points.GetIncreaseAmount;
        events.saveScore += points.SaveScore;
        textObject.text = points.currentLevelPoints.ToString();
    }

    private void OnDisable()
    {
        events.saveScore -= points.SaveScore;
        events.increaseScore += points.GetIncreaseAmount;
    }

    private void Update()
    {
        events.CheckScoreIncreaseEvent();
        events.CheckSaveScoreEvent();
        textObject.text = points.currentLevelPoints.ToString();
    }
}

using System;
using TMPro;
using UnityEngine;

public class OnScreenTimer : MonoBehaviour
{
    [SerializeField] private int timer;
    private TextMeshProUGUI text;
    private float internalTimer;
    private bool timeRemaining = true;
    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.SetText(timer.ToString());
        internalTimer = timer;
    }

    private void Update()
    {
        if (timeRemaining)
        {
            internalTimer -= Time.deltaTime;
            text.SetText(Mathf.CeilToInt(internalTimer).ToString());
        }
        
        if (internalTimer <= 0)
        {
            timeRemaining = false;
            text.SetText("Out of time...");
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    private Image bar;
    private SprintManager sprintManager;
    private float staminaValue;
    private readonly Color defaultColor = new Color(0, 255, 255);
    private readonly Color depletedColor = new Color(255, 134, 0);
    private void OnEnable()
    {
        bar = GetComponent<Image>();
        sprintManager = FindAnyObjectByType<SprintManager>();
        if (sprintManager == null)
        {
            gameObject.SetActive(false);
            return;
        }
        staminaValue = sprintManager.GetCurrentStaminaPercentage();
    }

    private void FixedUpdate()
    {
        staminaValue = sprintManager.GetCurrentStaminaPercentage();
        bar.fillAmount = staminaValue;
        bar.color = sprintManager.staminaDepleted ? depletedColor : defaultColor;
    }
}

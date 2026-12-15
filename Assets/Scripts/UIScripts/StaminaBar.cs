using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    private Image bar;
    private FourDirTopDown playerMovement;
    private float staminaValue;
    private readonly Color defaultColor = new Color(0, 255, 255);
    private readonly Color depletedColor = new Color(255, 134, 0);
    private void OnEnable()
    {
        bar = GetComponent<Image>();
        playerMovement = FindFirstObjectByType<FourDirTopDown>();
        if (playerMovement == null)
        {
            gameObject.SetActive(false);
            return;
        }
        staminaValue = playerMovement.GetCurrentStaminaPercentage();
    }

    private void FixedUpdate()
    {
        staminaValue = playerMovement.GetCurrentStaminaPercentage();
        bar.fillAmount = staminaValue;
        bar.color = playerMovement.staminaDepleted ? depletedColor : defaultColor;
    }
}

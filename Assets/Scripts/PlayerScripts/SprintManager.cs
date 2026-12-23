using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SprintManager : MonoBehaviour
{
    [SerializeField] private EventManager eventManager;
    [Header("Player Body")] 
    [SerializeField] private GameObject playerBody;
    
    [Header("Values")]
    [SerializeField] private float maxSprintStamina;
    [SerializeField] private float sprintStaminaCost;
    [SerializeField] private float sprintStaminaRecharge;
    [SerializeField] private float sprintRechargeCooldown;

    public bool staminaDepleted;
    public bool isSprinting;
    private Coroutine sprinting, recharging;
    public bool playerHidden;
    private float rechargeTimer,
        currentStamina;
    

    private void Awake()
    {
        if (eventManager == null)
        {
            Debug.LogError("SprintManager in ---Player---/PlayerInputs is missing required EventManager");
        }
        currentStamina = maxSprintStamina;
    }

    private void Start()
    {
        eventManager.hidingEvent += () =>
        {
            if (!playerHidden && isSprinting) isSprinting = false;
            playerHidden = !playerHidden;
            if (sprinting != null)
            {
                StopCoroutine(sprinting);
                sprinting = null;
            }
            if (recharging == null)
            {
                recharging = StartCoroutine(RechargeStamina());
                Debug.Log(sprinting);
            }
        };
    }

    public void UpdateSprintStamina()
    {
        if (!playerHidden && isSprinting && !staminaDepleted)
        {
            if (recharging != null)
            {
                StopCoroutine(recharging);
                recharging = null;
            }
            if (sprinting == null)
                sprinting = StartCoroutine(SpendStamina());
            rechargeTimer = 0;
            if (currentStamina.Equals(0))
            {
                isSprinting = false;
                staminaDepleted = true;
            }
        }
        else
        {
            if (sprinting != null)
            {
                StopCoroutine(sprinting);
                sprinting = null;
            }
            rechargeTimer += Time.deltaTime;
            if (rechargeTimer >= sprintRechargeCooldown &&
                recharging == null)
            {
                recharging = StartCoroutine(RechargeStamina());
            }

            if (staminaDepleted)
            {
                if (currentStamina.Equals(maxSprintStamina))
                {
                    staminaDepleted = false;
                }
            }
        }
    }

    public float GetCurrentStaminaPercentage()
    {
        return currentStamina / maxSprintStamina;
    }
    IEnumerator SpendStamina()
    {
        while (currentStamina > 0)
        {
            currentStamina -= Time.deltaTime * sprintStaminaCost;
            yield return null;
        }

        currentStamina = 0;
    }
    IEnumerator RechargeStamina()
    {
        while (currentStamina <= maxSprintStamina)
        {
            currentStamina += Time.deltaTime * sprintStaminaRecharge;
            yield return null;
        }
        currentStamina = maxSprintStamina;
    }
    public void StartRecharge()
    {
        StartCoroutine(RechargeStamina());
    }
}

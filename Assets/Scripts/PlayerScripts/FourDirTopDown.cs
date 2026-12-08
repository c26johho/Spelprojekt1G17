using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class FourDirTopDown : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("The players default movement speed")]
    [SerializeField] private float sneakSpeed;
    [SerializeField] private float sprintSpeed;
    [Header("Sprint")]
    [SerializeField] private float maxSprintStamina;
    [SerializeField] private float sprintStaminaCost;
    [SerializeField] private float sprintStaminaRecharge;
    [SerializeField] private float sprintRechargeCooldown;


    public float SprintStamina;
    public float RechargeCooldown;
    
    public bool controlEnabled { get; set; } = true;

    private Vector2 moveInput;
    private Vector2 inputDirection;
    private string animationDirection;
    private bool isSprinting, staminaDepleted;
    private Rigidbody2D rb;
    private float currentStamina, rechargeTimer;
    private Coroutine sprinting, recharging;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        currentStamina = maxSprintStamina;
    }

    // Fixed update handles movement of the Rigidbody2D
    private void FixedUpdate()
    {
        if (controlEnabled)
        {
            if (!isSprinting)
                rb.linearVelocity = inputDirection * sneakSpeed;
            else
                rb.linearVelocity = inputDirection * sprintSpeed;
        }
    }

    private void Update()
    {
        UpdateSprintStamina();
        SprintStamina = currentStamina;
        RechargeCooldown = rechargeTimer;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>().normalized;
        inputDirection = GetDirection(moveInput);
    }

    private Vector2 GetDirection(Vector2 input)
    {
        Vector2 moveDirection = Vector2.zero;
        //Up
        if (input.y > 0)
        {
            animationDirection = "Up";
            moveDirection = new Vector2(0, 1);
        }
        //Down
        else if (input.y < 0)
        {
            animationDirection = "Down";
            moveDirection = new Vector2(0, -1);
        }
        //Right
        else if (input.x > 0)
        {
            animationDirection = "Right";
            moveDirection = new Vector2(1, 0);
        }
        //Left
        else if (input.x < 0)
        {
            animationDirection = "Left";
            moveDirection = new Vector2(-1, 0);
        }

        return moveDirection;
    }

    public void Sprint(InputAction.CallbackContext context)
    {
        if (moveInput.normalized.magnitude.CompareTo(0) != 0 && !staminaDepleted)
            isSprinting = true;
        if (context.canceled)
            isSprinting = false;
    }

    private void UpdateSprintStamina()
    {
        if (isSprinting && !staminaDepleted)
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
}

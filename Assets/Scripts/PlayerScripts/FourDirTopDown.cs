using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;


public class FourDirTopDown : MonoBehaviour
{
    [Header("Animations")] 
    [SerializeField] private Animator animator;

    [SerializeField] private RuntimeAnimatorController walkController;
    [SerializeField] private RuntimeAnimatorController sprintController;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Header("Movement")]
    [Tooltip("The players default movement speed")]
    [SerializeField] private float sneakSpeed;
    [SerializeField] private float sprintSpeed;
    [Header("Sprint")]
    [SerializeField] private float maxSprintStamina;
    [SerializeField] private float sprintStaminaCost;
    [SerializeField] private float sprintStaminaRecharge;
    [SerializeField] private float sprintRechargeCooldown;
    
    
    public bool controlEnabled { get; set; } = true;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 inputDirection;
    private string animationDirection;
    private bool isSprinting;
    public bool staminaDepleted { get; private set; }
    private float currentStamina, rechargeTimer;
    private Coroutine sprinting, recharging;
    private List<string> inputs;
    private float refX, refY;

    private InputAction lastPressed, leftAction, rightAction, upAction, downAction;
    private void Awake()
    {
        inputDirection = Vector2.zero;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        currentStamina = maxSprintStamina;
        inputs = new List<string>();
    }

    // Fixed update handles movement of the Rigidbody2D
    private void FixedUpdate()
    {
        if (controlEnabled)
        {
            if (!isSprinting)
                rb.linearVelocity = GetDirectionFromList() * sneakSpeed;
            else
                rb.linearVelocity = GetDirectionFromList() * sprintSpeed;
        }
        AnimationUpdate();

    }

    private void Update()
    {
        UpdateSprintStamina();
        Debug.Log(rb.linearVelocity);
    }

    private void AnimationUpdate()
    {
        animator.runtimeAnimatorController = isSprinting ? sprintController : walkController;
        spriteRenderer.flipX = rb.linearVelocityX < 0;
        animator.SetFloat("velocityX", rb.linearVelocityX);
        animator.SetFloat("velocityY", rb.linearVelocityY);
        
        animator.SetBool("notMoving", rb.linearVelocity == Vector2.zero);
        animator.SetBool("isSprinting", isSprinting);
    }
    public void OnMoveDirectional(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            inputs.Remove(ctx.action.activeControl.name);
            inputs.Add(ctx.action.activeControl.name);
        }
        if (ctx.canceled)
        {
            inputs.Remove(ctx.action.activeControl.name);
        }
    }
    private Vector2 GetDirectionFromList()
    {
        switch (inputs.LastOrDefault())
        {
            case "a" or "leftArrow":
                return new Vector2(-1, 0);
            case "d" or "rightArrow":
                return new Vector2(1, 0);
            case "w" or "upArrow":
                return new Vector2(0, 1);
            case "s" or "downArrow":
                return new Vector2(0, -1);
            default:
                return Vector2.zero;
        }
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
        if (GetDirectionFromList() != Vector2.zero && !staminaDepleted)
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
}

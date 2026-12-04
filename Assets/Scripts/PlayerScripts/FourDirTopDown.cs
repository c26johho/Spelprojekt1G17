using System;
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
    public bool controlEnabled { get; set; } = true;

    private Vector2 moveInput;
    private Vector2 inputDirection;
    private string animationDirection;
    private bool isSprinting;
    private Rigidbody2D rb;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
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

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>().normalized;
        inputDirection = GetDirection(moveInput);
    }

    private Vector2 GetDirection(Vector2 input)
    {
        Vector2 moveDirection = Vector2.zero;
        //Up
        if (moveInput.y > 0)
        {
            animationDirection = "Up";
            moveDirection = new Vector2(0, 1);
        }
        //Down
        else if (moveInput.y < 0)
        {
            animationDirection = "Down";
            moveDirection = new Vector2(0, -1);
        }
        //Right
        else if (moveInput.x > 0)
        {
            animationDirection = "Right";
            moveDirection = new Vector2(1, 0);
        }
        //Left
        else if (moveInput.x < 0)
        {
            animationDirection = "Left";
            moveDirection = new Vector2(-1, 0);
        }

        return moveDirection;
    }

    public void Sprint(InputAction.CallbackContext context)
    {
        isSprinting = true;
        if (context.canceled)
            isSprinting = false;

    }
}

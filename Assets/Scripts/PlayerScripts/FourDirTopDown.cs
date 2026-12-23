using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;


public class FourDirTopDown : MonoBehaviour
{
    [Header("Managers")] 
    [SerializeField] private InputManager inputManager;
    [SerializeField] private SprintManager sprintManager;
    
    [Header("Animations")] 
    [SerializeField] private Animator animator;

    [SerializeField] private RuntimeAnimatorController walkController;
    [SerializeField] private RuntimeAnimatorController sprintController;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Header("Movement")]
    [Tooltip("The players default movement speed")]
    [SerializeField] private float sneakSpeed;
    [SerializeField] private float sprintSpeed;
    
    public bool controlEnabled { get; set; } = true;

    private Rigidbody2D rb;
    private List<string> inputs;
    private float refX, refY;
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
            if (!sprintManager.isSprinting)
                rb.linearVelocity = inputManager.GetDirectionFromList() * sneakSpeed;
            else
                rb.linearVelocity = inputManager.GetDirectionFromList() * sprintSpeed;
        }
        AnimationUpdate();
    }
    
    private void Update()
    {
        sprintManager.UpdateSprintStamina(); 
    }

    private void AnimationUpdate()
    {
        animator.runtimeAnimatorController = sprintManager.isSprinting ? sprintController : walkController;
        spriteRenderer.flipX = rb.linearVelocityX < 0;
        animator.SetFloat("velocityX", rb.linearVelocityX);
        animator.SetFloat("velocityY", rb.linearVelocityY);
        
        animator.SetBool("notMoving", rb.linearVelocity == Vector2.zero);
        animator.SetBool("isSprinting", sprintManager.isSprinting);
    }

}

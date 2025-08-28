using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : MonoBehaviour
{
    //-----------------------------------------------------Attack Variables-----------------------------------------------------//
    public float AttackRange = 1.5f; // Initialized
    public float AttackDamage = 20f; // Initialized
    public LayerMask Enemy; // Singular, matches "Enemy" layer
    public bool IsAttacking;
    //-----------------------------------------------------Attack Variables-----------------------------------------------------//

    //-----------------------------------------------------Movement Variables-----------------------------------------------------//
    public Vector3 Velocity;
    public PlayerInput PlayerInput;
    public CharacterController characterController;
    public Vector2 _2DMovement;
    public Vector3 movementInput;
    public float turnVelocity;
    public Vector3 moveDir;
    public float targetAngle;
    public Transform CamRot;
    public float MoveSpeed = 5f;
    public float RunSpeed = 8f;
    public float smoothTime = 0.1f;
    public bool IsRunning;
    //-----------------------------------------------------Movement Variables-----------------------------------------------------//

    //-----------------------------------------------------Jump Variables-----------------------------------------------------//
    public bool IsJumping;
    public float FallMultiplier = 2.5f;
    public float InitialVelocity;
    public float groundedGravity = -0.1f;
    public float Gravity;
    public float TotalJumpTime = 1f;
    public float JumpHeight = 1.5f;
    //-----------------------------------------------------Jump Variables-----------------------------------------------------//

    //-----------------------------------------------------States-----------------------------------------------------//
    public PlayerIdleState IdleState;
    public PlayerJumpState JumpState;
    public PlayerAttack AttackState;
    public PlayerWalkState WalkState;
    private PlayerBaseState _currentState;
    //-----------------------------------------------------States-----------------------------------------------------//

    void Awake()
    {
        PlayerInput = new PlayerInput();
        characterController = GetComponent<CharacterController>();
        CamRot = Camera.main.transform;
        if (CamRot == null)
        {
            Debug.LogError("Main Camera not found! Please assign CamRot in the Inspector.");
        }
        PlayerInput.Movement.Attack.performed += ctx =>
        {
            IsAttacking = true;
        };
        PlayerInput.Movement.Walk.performed += ctx =>
        {
            _2DMovement = ctx.ReadValue<Vector2>();
            movementInput.x = _2DMovement.x;
            movementInput.z = _2DMovement.y;
            moveDir = new Vector3(_2DMovement.x, 0f, _2DMovement.y).normalized;
        };
        PlayerInput.Movement.Walk.canceled += ctx =>
        {
            _2DMovement = Vector2.zero;
            movementInput = Vector3.zero;
            moveDir = Vector3.zero;
        };
        PlayerInput.Movement.Jump.started += ctx =>
        {
            IsJumping = true;
        };
        PlayerInput.Movement.Run.started += ctx =>
        {
            IsRunning = true;
        };
        PlayerInput.Movement.Run.canceled += ctx =>
        {
            IsRunning = false;
        };
    }

    void OnEnable()
    {
        PlayerInput.Movement.Enable();
    }

    void OnDisable()
    {
        PlayerInput.Movement.Disable();
    }

    public void SetState(PlayerBaseState newState)
    {
        if (_currentState != null)
        {
            _currentState.ExitState();
        }
        _currentState = newState;
        _currentState.EnterState();
    }

    void Start()
    {
        float TimeToApex = TotalJumpTime / 2;
        Gravity = (-2 * JumpHeight) / (Mathf.Pow(TimeToApex, 2));
        InitialVelocity = (2 * JumpHeight) / TimeToApex;
        IdleState = new PlayerIdleState(this);
        WalkState = new PlayerWalkState(this);
        JumpState = new PlayerJumpState(this);
        AttackState = new PlayerAttack(this);
        SetState(IdleState);
        Enemy = LayerMask.GetMask("Enemy"); // Set layer mask
    }

    void Update()
    {
        ApplyGravity();
        _currentState.UpdateState();
    }

    void ApplyGravity()
    {
        bool isFalling = Velocity.y <= 0;
        if (characterController.isGrounded)
        {
            Velocity.y = groundedGravity;
        }
        else if (isFalling)
        {
            float currentVelocity = Velocity.y;
            float newVelocity = currentVelocity + (Gravity * FallMultiplier * Time.deltaTime);
            Velocity.y = (currentVelocity + newVelocity) / 2;
        }
        else
        {
            float currentVelocity = Velocity.y;
            float newVelocity = currentVelocity + (Gravity * Time.deltaTime);
            Velocity.y = (currentVelocity + newVelocity) / 2;
        }
    }

    public Vector3 CalculateMovement()
    {
        Vector3 finalMovement = new Vector3(0f, Velocity.y, 0f);
        if (moveDir.sqrMagnitude > 0.01f && CamRot != null)
        {
            float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg + CamRot.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnVelocity, smoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            finalMovement = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward * (IsRunning ? RunSpeed : MoveSpeed);
            finalMovement.y = Velocity.y;
        }
        return finalMovement;
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Professional character controller for a ghost entity with smooth movement and rotation.
/// Supports both keyboard and gamepad input with camera-relative movement.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class GhostController : MonoBehaviour
{
    #region Serialized Fields

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 15f;
    
    [Header("Rotation Settings")]
    [SerializeField] private RotationMode rotationMode = RotationMode.MovementDirection;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float rotationSmoothTime = 0.12f;
    [SerializeField] private bool instantRotationOnInput = false;
    
    [Header("Physics Settings")]
    [SerializeField] private bool useGravity = true;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundedStickForce = -2f;
    
    [Header("Input Settings")]
    [SerializeField] private float inputDeadzone = 0.15f;
    [SerializeField] private bool normalizeDigonalInput = true;
    
    [Header("References")]
    [SerializeField] private bool useCameraRelative = true;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform modelTransform; // Optional: separate model for rotation

    #endregion

    #region Private Fields

    private CharacterController controller;
    private Vector3 currentVelocity;
    private Vector3 verticalVelocity;
    private Vector2 currentInput;
    private Vector2 smoothedInput;
    private Vector2 inputVelocity;
    private float currentRotationVelocity;
    private float targetRotation;
    private bool isMoving;

    #endregion

    #region Enums

    public enum RotationMode
    {
        MovementDirection,  // Rotate to face movement direction
        CameraForward,      // Always face camera forward
        Strafe             // Don't rotate, allow strafing
    }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        InitializeComponents();
    }

    private void Update()
    {
        HandleInput();
        UpdateMovement();
        UpdateRotation();
        ApplyGravity();
    }

    #endregion

    #region Initialization

    private void InitializeComponents()
    {
        controller = GetComponent<CharacterController>();
        
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // If no model transform specified, rotate the whole object
        if (modelTransform == null)
        {
            modelTransform = transform;
        }
    }

    #endregion

    #region Input Handling

    private void HandleInput()
    {
        currentInput = ReadMoveInput();
        
        // Apply deadzone
        if (currentInput.magnitude < inputDeadzone)
        {
            currentInput = Vector2.zero;
        }
        
        // Smooth input for more natural feel
        smoothedInput = Vector2.SmoothDamp(
            smoothedInput, 
            currentInput, 
            ref inputVelocity, 
            0.1f
        );
        
        isMoving = currentInput.sqrMagnitude > 0.01f;
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 input = Vector2.zero;
        
        // Keyboard input
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) input.y += 1f;
            if (kb.sKey.isPressed) input.y -= 1f;
            if (kb.dKey.isPressed) input.x += 1f;
            if (kb.aKey.isPressed) input.x -= 1f;
        }

        // Gamepad input (overrides keyboard if active)
        Gamepad gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 stickInput = gp.leftStick.ReadValue();
            if (stickInput.sqrMagnitude > input.sqrMagnitude)
            {
                input = stickInput;
            }
        }

        // Normalize diagonal input if needed
        if (normalizeDigonalInput && input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }

        return input;
    }

    #endregion

    #region Movement

    private void UpdateMovement()
    {
        if (useCameraRelative && cameraTransform == null)
        {
            Debug.LogWarning("Camera transform not assigned!");
            return;
        }

        Vector3 moveDirection = CalculateMoveDirection(smoothedInput);
        
        // Smoothly accelerate/decelerate
        float targetSpeed = isMoving ? moveSpeed : 0f;
        float speedChangeRate = isMoving ? acceleration : deceleration;
        
        currentVelocity = Vector3.MoveTowards(
            currentVelocity,
            moveDirection * targetSpeed,
            speedChangeRate * Time.deltaTime
        );

        // Apply movement
        Vector3 movement = currentVelocity + verticalVelocity;
        controller.Move(movement * Time.deltaTime);
    }

    private Vector3 CalculateMoveDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.001f)
            return Vector3.zero;

        // Choose reference directions
        Vector3 forward;
        Vector3 right;

        if (useCameraRelative && cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;
        }
        else
        {
            forward = transform.forward;
            right = transform.right;
        }
        
        // Flatten to ground plane
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // Calculate movement direction
        Vector3 direction = (forward * input.y + right * input.x);
        
        return direction.normalized;
    }

    #endregion

    #region Rotation

    private void UpdateRotation()
    {
        switch (rotationMode)
        {
            case RotationMode.MovementDirection:
                RotateTowardsMovement();
                break;
            
            case RotationMode.CameraForward:
                RotateTowardsCamera();
                break;
            
            case RotationMode.Strafe:
                // No rotation needed
                break;
        }
    }

    private void RotateTowardsMovement()
    {
        if (!isMoving)
            return;

        Vector3 moveDirection = CalculateMoveDirection(currentInput);
        
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            
            if (instantRotationOnInput)
            {
                // Instant rotation
                modelTransform.rotation = Quaternion.Euler(0f, targetAngle, 0f);
            }
            else
            {
                // Smooth rotation
                float smoothAngle = Mathf.SmoothDampAngle(
                    modelTransform.eulerAngles.y,
                    targetAngle,
                    ref currentRotationVelocity,
                    rotationSmoothTime
                );
                
                // Apply rotation speed limit
                float limitedAngle = Mathf.MoveTowardsAngle(
                    modelTransform.eulerAngles.y,
                    smoothAngle,
                    rotationSpeed * Time.deltaTime
                );
                
                modelTransform.rotation = Quaternion.Euler(0f, limitedAngle, 0f);
            }
        }
    }

    private void RotateTowardsCamera()
    {
        if (cameraTransform == null)
            return;

        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        if (cameraForward.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime / 100f
            );
        }
    }

    #endregion

    #region Physics

    private void ApplyGravity()
    {
        if (!useGravity)
        {
            verticalVelocity = Vector3.zero;
            return;
        }

        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = groundedStickForce;
        }
        else
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }
    }

    #endregion

    #region Public API

    /// <summary>
    /// Gets the current movement speed as a normalized value (0-1).
    /// </summary>
    public float GetNormalizedSpeed()
    {
        Vector3 horizontalVelocity = currentVelocity;
        horizontalVelocity.y = 0f;
        return Mathf.Clamp01(horizontalVelocity.magnitude / Mathf.Max(0.01f, moveSpeed));
    }

    /// <summary>
    /// Gets the actual movement speed in units per second.
    /// </summary>
    public float GetCurrentSpeed()
    {
        Vector3 horizontalVelocity = currentVelocity;
        horizontalVelocity.y = 0f;
        return horizontalVelocity.magnitude;
    }

    /// <summary>
    /// Gets the current movement direction.
    /// </summary>
    public Vector3 GetMoveDirection()
    {
        Vector3 direction = currentVelocity;
        direction.y = 0f;
        return direction.normalized;
    }

    /// <summary>
    /// Checks if the character is currently moving.
    /// </summary>
    public bool IsMoving()
    {
        return isMoving;
    }

    /// <summary>
    /// Checks if the character is grounded.
    /// </summary>
    public bool IsGrounded()
    {
        return controller.isGrounded;
    }

    /// <summary>
    /// Sets the movement speed.
    /// </summary>
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = Mathf.Max(0f, speed);
    }

    /// <summary>
    /// Sets the rotation mode.
    /// </summary>
    public void SetRotationMode(RotationMode mode)
    {
        rotationMode = mode;
    }

    #endregion

    #region Debug

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        // Draw movement direction
        Gizmos.color = Color.green;
        Vector3 origin = transform.position + Vector3.up;
        Gizmos.DrawRay(origin, currentVelocity.normalized * 2f);

        // Draw input direction
        if (cameraTransform != null && currentInput.sqrMagnitude > 0.01f)
        {
            Gizmos.color = Color.yellow;
            Vector3 inputDir = CalculateMoveDirection(currentInput);
            Gizmos.DrawRay(origin, inputDir * 1.5f);
        }
    }

    #endregion
}

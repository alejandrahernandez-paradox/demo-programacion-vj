
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float rotationSpeed = 120f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6.5f;
    [SerializeField] private float groundCheckRadius = 0.25f;

    // Variables auxiliares
    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    // Initialize Rigidbody
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Input System
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpRequested = true;
        }
    }

    // Physics Update
    private void FixedUpdate()
    {
        CheckGround();
        Move();
        HandleJump();
    }

    // Ground Detection
    private void CheckGround()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }
    }

    // Character Movement
    private void Move()
    {
        // A/D: Rotate character on Y axis
        float yawDelta = moveInput.x *
                         rotationSpeed *
                         Time.fixedDeltaTime;

        Quaternion newRotation = rb.rotation *
            Quaternion.Euler(0f, yawDelta, 0f);

        rb.MoveRotation(newRotation);

        // W/S: Move forward or backward
        Vector3 forward = newRotation * Vector3.forward;

        forward.y = 0f;
        forward.Normalize();

        Vector3 horizontalVelocity =
            forward * (moveInput.y * moveSpeed);

        rb.linearVelocity = new Vector3(
            horizontalVelocity.x,
            rb.linearVelocity.y,
            horizontalVelocity.z
        );
    }

    // Jump Control
    private void HandleJump()
    {
        if (!jumpRequested) return;

        jumpRequested = false;

        if (isGrounded)
        {
            // Reset vertical velocity
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );
        }
    }
}

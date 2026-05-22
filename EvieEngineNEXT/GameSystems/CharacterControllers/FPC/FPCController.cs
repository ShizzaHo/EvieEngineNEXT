using UnityEngine;

public class FPCController : MonoBehaviour
{
    [Header("Привязки")]
    public Rigidbody rb;
    public Transform cameraTransform;
    public Transform groundCheck;

    [Header("Настройки движения")]
    public float walkSpeed = 10f;
    public float sprintSpeed = 15f;

    [Header("Настройки прыжка")]
    public float jumpForce = 6f;
    public float groundDistance = 1.0f;
    public LayerMask groundLayer;
    
    [Header("Гравитация")]
    public float fallMultiplier = 2.5f;

    private bool isGrounded;
    private bool jumpRequested;
    
    public bool IsGrounded => isGrounded;
    
    public float LastJumpTime { get; private set; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
            LastJumpTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        GroundCheck();
        CharacterMovement();
        CharacterJump();
        BetterGravity();
    }
    
    private void BetterGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(
                Vector3.up * Physics.gravity.y * (fallMultiplier - 1),
                ForceMode.Acceleration
            );
        }
    }

    private void CharacterMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        float currentSpeed =
            Input.GetKey(KeyCode.LeftShift)
                ? sprintSpeed
                : walkSpeed;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            forward * vertical +
            right * horizontal;

        moveDirection.Normalize();

        Vector3 targetVelocity =
            moveDirection * currentSpeed;

        Vector3 velocity = rb.linearVelocity;

        // Полный контроль на земле
        if (isGrounded)
        {
            rb.linearVelocity = new Vector3(
                targetVelocity.x,
                velocity.y,
                targetVelocity.z
            );
        }
        // В воздухе сохраняем инерцию,
        // но можем менять направление
        else
        {
            Vector3 airVelocity = new Vector3(
                velocity.x,
                0f,
                velocity.z
            );

            Vector3 velocityDifference =
                targetVelocity - airVelocity;

            rb.AddForce(
                velocityDifference * 3f,
                ForceMode.Acceleration
            );
        }
    }

    private void CharacterJump()
    {
        if (!jumpRequested || !isGrounded)
            return;

        jumpRequested = false;

        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }

    private void GroundCheck() 
    {
        isGrounded = Physics.Raycast(
            groundCheck.position,
            Vector3.down,
            groundDistance,
            groundLayer
        );
    }

    private void OnDrawGizmos()
    {
        if (groundCheck == null) return;

        Gizmos.color = isGrounded
            ? Color.green
            : Color.red;

        Gizmos.DrawLine(
            groundCheck.position,
            groundCheck.position + Vector3.down * groundDistance
        );
    }
}
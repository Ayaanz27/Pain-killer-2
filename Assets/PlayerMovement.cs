
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;

    [Header("Rotation")]
    public float rotationSpeed = 15f;

    [Header("Jumping")]
    public float jumpForce = 25f;
    
    private Rigidbody rb;
    private Animator animator;
    private Vector3 movementInput;

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        // Prevent animation root motion from moving the player.
        animator.applyRootMotion = false;

        // Configure Rigidbody physics.
        rb.freezeRotation = true;
        rb.useGravity = true;
    }

    void Update()
    {
        // Read movement input.
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        movementInput = new Vector3(horizontal, 0f, vertical);
        movementInput = Vector3.ClampMagnitude(movementInput, 1f);

        // Update walking animation.
        animator.SetFloat("Speed", movementInput.magnitude);

        // Jump only when Space is pressed and the player is grounded.
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Prevent another jump until the player lands.
            isGrounded = false;

            // Apply an upward impulse.
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetBool("IsJumping", true);
        }
    }

    void FixedUpdate()
    {
        // Move horizontally while preserving vertical velocity.
        Vector3 move = movementInput * walkSpeed;

        rb.linearVelocity = new Vector3(
            move.x,
            rb.linearVelocity.y,
            move.z
        );

        // Wake the Rigidbody if necessary.
        if (rb.IsSleeping())
        {
            rb.WakeUp();
        }

        // Rotate toward the movement direction.
        if (movementInput.magnitude > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movementInput);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            ));
        }
    }

    void OnCollisionStay(Collision collision)
    {
        // Treat contact with a surface beneath the player as grounded.
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                animator.SetBool("IsJumping", false);
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // Grounding is confirmed again by OnCollisionStay.
    }
}
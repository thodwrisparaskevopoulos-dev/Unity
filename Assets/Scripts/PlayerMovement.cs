using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 6f;
    public float gravity = -9.81f;
    public float jumpHeight = 1f;

    // Better jump/fall feel
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public float terminalVelocity = -20f;

    Vector3 velocity;
    bool isGrounded;
    bool wasGrounded;
    bool canJump = true;

    public float crouchHeight = 1f;
    public float normalHeight = 1.8f;
    public float crouchSpeed = 3f;

    // Reference to PlayerHealth
    public PlayerHealth playerHealth;

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth component not found on the player!");
        }
    }

    void Update()
    {
        // Ground check
        isGrounded = controller.isGrounded;

        if (!wasGrounded && isGrounded)
        {
            canJump = true;
        }

        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        wasGrounded = isGrounded;

        // Movement input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        // Jump
        if (Input.GetButtonDown("Jump") && canJump)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            canJump = false;
        }

        // Gravity
        if (velocity.y < 0)
        {
            velocity.y += gravity * fallMultiplier * Time.deltaTime;
        }
        else if (velocity.y > 0 && !Input.GetButton("Jump"))
        {
            velocity.y += gravity * lowJumpMultiplier * Time.deltaTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        velocity.y = Mathf.Max(velocity.y, terminalVelocity);

        controller.Move(velocity * Time.deltaTime);

        // Crouch
        if (Input.GetKey(KeyCode.LeftControl))
        {
            controller.height = crouchHeight;
            speed = crouchSpeed;
        }
        else
        {
            controller.height = normalHeight;
            speed = 6f;
        }

        // 🧪 TEST DAMAGE (πάτα H)
        if (Input.GetKeyDown(KeyCode.H) && playerHealth != null)
        {
            playerHealth.TakeDamage(10);
        }

        if (playerHealth != null)
        {
            Debug.Log("Grounded: " + isGrounded + " | Health: " + playerHealth.currentHealth);
        }
    }

    // Remove health logic from here. Use PlayerHealth for all health operations.
}
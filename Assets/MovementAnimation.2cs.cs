using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementAnimation : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float doubleJumpForce = 7f;
    [SerializeField] private int maxJumps = 1;

    private int jumpsLeft;

    [Header("Fall Settings")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [Header("Ground Check")]
    [SerializeField] private float groundRaycastDistance = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb2D;
    private Collider2D playerCollider;
    private Animator animator; // 🎬 přidáno pro animace
    private Vector3 baseScale;

    private bool isGrounded;
    private Vector2 inputMoveDirection;
    private float inputJump;
    private bool desiredJump;

    public Transform deadZoneTrigger;
    public ParticleSystem newparticleSystem;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>(); // 🎬 inicializace Animatoru
        jumpsLeft = maxJumps;

        baseScale = new Vector3(
            Mathf.Abs(transform.localScale.x),
            Mathf.Abs(transform.localScale.y),
            Mathf.Abs(transform.localScale.z)
        );

        if (newparticleSystem == null)
            newparticleSystem = GetComponent<ParticleSystem>();
    }

    private void OnMove(InputValue moveValue)
    {
        inputMoveDirection = moveValue.Get<Vector2>();

        if (inputMoveDirection.magnitude > 0 && isGrounded)
            PlayParticle();
    }

    private void OnJump(InputValue jumpValue)
    {
        inputJump = jumpValue.Get<float>();

        if (inputJump > 0)
        {
            desiredJump = true;
            PlayParticle();
        }
        else
        {
            desiredJump = false;
        }
    }

    private void Update()
    {
        float horizontalInput = inputMoveDirection.x;
        Vector2 moveDirection = new Vector2(horizontalInput, 0f).normalized;
        rb2D.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rb2D.linearVelocity.y);

        // 🎬 Nastavení směru pohledu se zachováním původního Scale
        if (horizontalInput > 0.1f)
            transform.localScale = new Vector3(baseScale.x, baseScale.y, baseScale.z);
        else if (horizontalInput < -0.1f)
            transform.localScale = new Vector3(-baseScale.x, baseScale.y, baseScale.z);

        // Skoky
        if (desiredJump)
        {
            if (isGrounded || jumpsLeft > 0)
            {
                if (!isGrounded)
                {
                    jumpsLeft--;
                    rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, doubleJumpForce);
                }
                else
                {
                    rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
                }
                desiredJump = false;
            }
        }

        // Rychlejší pád
        if (rb2D.linearVelocity.y < 0)
        {
            rb2D.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb2D.linearVelocity.y > 0 && !desiredJump)
        {
            rb2D.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        isGrounded = IsGrounded();
        if (isGrounded) jumpsLeft = maxJumps;

        if (deadZoneTrigger != null)
        {
            Vector3 newPosition = deadZoneTrigger.position;
            newPosition.x = transform.position.x;
            deadZoneTrigger.position = newPosition;
        }

        // 🎬 Volání animací
        UpdateAnimations(horizontalInput);
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCollider.bounds.center, Vector2.down,
            playerCollider.bounds.extents.y + groundRaycastDistance, groundLayer);
        return hit.collider != null;
    }

    private void PlayParticle()
    {
        if (newparticleSystem != null && !newparticleSystem.isPlaying)
            newparticleSystem.Play();
    }

    // 🎬 Animace podle pohybu a stavu
    private void UpdateAnimations(float horizontalInput)
    {
        if (animator == null) return;

        bool isWalking = Mathf.Abs(horizontalInput) > 0.1f;

        animator.SetBool("isWalking", isWalking);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetFloat("velocityY", rb2D.linearVelocity.y);
    }
}

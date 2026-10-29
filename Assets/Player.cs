using System;
using System.IO;
using UnityEditor.Callbacks;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Animator))]

public class Player : MonoBehaviour
{
    
    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float horizontalAccel = 0.6f;
    
    [Header("Ground Check Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkRadius;
    [SerializeField] private float checkDistance;

    [Header("Cooldown Settings")]
    [SerializeField] private float dodgeCooldown = 1.5f;

    [Header("Attack Settings")]
    [SerializeField] private float swingArc = 300f;
    [SerializeField] private float swingDuration = 0.2f;

    
    
    private float lastDodgeTime = 0f;

    private Rigidbody playerRb;
    private Collider playerCollider;
    private InputSystem_Actions controls;
    private Animator anim;
    private GameObject swordCollider;
    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");
    private float horizontalInput;

    // Input flags
    private bool jumpRequested = false;
    private bool dodgeRequested = false;

    // Awake() is guaranteed to run before any script runs Start()
    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        controls = new InputSystem_Actions();
        anim = GetComponent<Animator>();
        swordCollider = transform.Find("Sword").gameObject;
        swordCollider.SetActive(false);

        Vector3 playerSize = playerCollider.bounds.size;
        checkRadius = playerSize.x / 2f;
        checkDistance = playerSize.y / 1.8f;

        playerRb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    void Start()
    {
        
    }

    // OnEnable() runs every time the object is enabled instead of just once like Start()
    void OnEnable()
    {
        controls.Player.Jump.performed += OnJumpTriggered;
        controls.Player.Dodge.performed += OnDodgeTriggered;
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Jump.performed -= OnJumpTriggered;
        controls.Player.Dodge.performed -= OnDodgeTriggered;
        controls.Player.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveVector = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();
        horizontalInput = moveVector.x;
        // Accounts for pressing of W and S which change horizontalInput to sqrt(2)/2
        if (horizontalInput > 0f)
        {
            horizontalInput = 1f;
        } else if (horizontalInput < 0f)
        {
            horizontalInput = -1f;
        }
        
    }

    void FixedUpdate()
    {
        Debug.Log(playerRb.linearVelocity.x);
        float currentSpeedX = Math.Abs(playerRb.linearVelocity.x);
        float nextSpeedX = currentSpeedX;
        float currentSignX = currentSpeedX == 0 ? 0 : currentSpeedX/playerRb.linearVelocity.x;

        // Makes sure nothing weird happens with the Z-axis
        Vector3 currentPos = transform.position;
        transform.position = new Vector3(currentPos.x, currentPos.y, 0f);
        // Ensure proper walking anim
        if (currentSpeedX > 0)
        {
            anim.SetBool(IsWalkingHash, true);
        }
        else
        {
            anim.SetBool(IsWalkingHash, false);
        }
        if (currentSignX == -1f)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (currentSignX == 1f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        // Ensure move speed is within proper bounds and decreases correctly
        if (currentSpeedX > moveSpeed)
        {   
            nextSpeedX -= horizontalAccel;
            playerRb.linearVelocity = new Vector3(currentSignX * nextSpeedX, playerRb.linearVelocity.y, 0f);
        } else
        {
            if (horizontalInput != 0)
            {
                if (currentSpeedX != 0 && currentSpeedX/playerRb.linearVelocity.x != horizontalInput)
                    {
                        nextSpeedX -= horizontalAccel * 2;
                        nextSpeedX *= -1f;
                    }
                else if (currentSpeedX + horizontalAccel <= moveSpeed)
                {
                    nextSpeedX = currentSpeedX + horizontalAccel;
                } else if (currentSpeedX <= moveSpeed && moveSpeed <= currentSpeedX + horizontalAccel)
                {
                    nextSpeedX = moveSpeed; 
                }
                playerRb.linearVelocity = new Vector3(horizontalInput * nextSpeedX, playerRb.linearVelocity.y, 0f);
            }
            else
            {
                if (currentSpeedX - horizontalAccel >= 0f)
                {
                    nextSpeedX = currentSpeedX - horizontalAccel;
                } else if (currentSpeedX >= 0f && 0f >= currentSpeedX - horizontalAccel)
                {
                nextSpeedX = 0f; 
                }
                // Get sign of velocity
                if (currentSpeedX != 0f)
                {
                    nextSpeedX *= currentSpeedX/playerRb.linearVelocity.x;
                }
                playerRb.linearVelocity = new Vector3(nextSpeedX, playerRb.linearVelocity.y, 0f);
            }
        }
        

        // Input flag checking
        if (jumpRequested)
        {
            if (IsGrounded())
            {
                playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, jumpForce, 0f);
            }
            jumpRequested = false;
        }
        if (dodgeRequested)
        {
            if (horizontalInput != 0 && Time.time >= lastDodgeTime + dodgeCooldown)
            {
                playerRb.linearVelocity = new Vector3(horizontalInput * moveSpeed * 3f, playerRb.linearVelocity.y, 0f);
                lastDodgeTime = Time.time;
            }
            dodgeRequested = false;
            
        }
    }

    private void OnJumpTriggered(InputAction.CallbackContext ctx)
    {   
        if (ctx.performed)
        {
            jumpRequested = true;
        }
    }

    private void OnDodgeTriggered(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            dodgeRequested = true;
        }
    }

    private void OnAttackTriggered(InputAction.CallbackContext ctx)
    {
        
    }

    private bool IsGrounded()
    {
        // Calculate bottom of player collider
        Vector3 bottom = transform.position + Vector3.up * checkRadius;
        bool ground_detected = Physics.SphereCast(bottom, checkRadius, Vector3.down, out RaycastHit hitInfo, checkDistance + 0.1f, groundLayer);
        return ground_detected;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 bottom = transform.position + Vector3.up * checkRadius;
        Gizmos.DrawWireSphere(bottom + Vector3.down * checkDistance, checkRadius);
    }
}

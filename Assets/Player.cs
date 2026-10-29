using System;
using System.IO;
using UnityEditor.Callbacks;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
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

    private Rigidbody playerRb;
    private Collider playerCollider;
    private InputSystem_Actions controls;
    private float horizontalInput;

    // Awake() is guaranteed to run before any script runs Start()
    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        controls = new InputSystem_Actions();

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
        controls.Player.Move.performed += OnMoveTriggered;
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Jump.performed -= OnJumpTriggered;
        controls.Player.Move.performed -= OnMoveTriggered;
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
            playerRb.linearVelocity = new Vector3(horizontalInput * nextSpeedX, playerRb.linearVelocity.y, playerRb.linearVelocity.z);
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
            playerRb.linearVelocity = new Vector3(nextSpeedX, playerRb.linearVelocity.y, playerRb.linearVelocity.z);
        }
      
    }

    private void OnJumpTriggered(InputAction.CallbackContext ctx)
    {   
        if (IsGrounded())
        {
            playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, jumpForce, playerRb.linearVelocity.z);
        }
        Debug.Log("hi");
    }

    private void OnMoveTriggered(InputAction.CallbackContext ctx)
    {
        Debug.Log("starts killing people");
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

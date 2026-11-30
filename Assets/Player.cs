using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using NUnit.Framework.Internal;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]

public class Player : MonoBehaviour
{
    
    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float horizontalAccel = 0.6f;
    
    [Header("Ground Check Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkRadius;
    [SerializeField] private float checkDistance;
    [SerializeField] protected DamagePopup damagePopupPrefab;


    [Header("Cooldown Settings")]
    [SerializeField] private float dodgeCooldown = 1.5f;
    

    [Header("Attack Settings")]
    [SerializeField] private float swingArc = 300f;
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private float swordAngle = 330f;
    [SerializeField] private TrailRenderer swordTrail;
    [SerializeField] private int health;
    [SerializeField] private Healthbar healthbar;
    [SerializeField] private GameObject healthbarObject;
    [SerializeField] private GameObject scoreCounterObject;

    
    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private List<AudioClip> lightAttackSoundBites;
    [SerializeField] private List<AudioClip> heavyAttackSoundBites;
    [SerializeField] private AudioClip playerDeathSoundBite;
    [SerializeField] private AudioClip playerDodgeSoundBite;
    [SerializeField] private AudioClip playerWinSoundBite;

    private float lastDodgeTime = 0f;
    private bool canDoubleJump = false;
    private bool isAttacking;
    // Keep track of the most recent attacks (for combos)
    private Queue<string> attackQueue = new Queue<string>();

    private Rigidbody playerRb;
    private int swordLayer;
    private int enemyLayer;
    private Collider playerCollider;
    private InputSystem_Actions controls;
    private Animator anim;
    private GameObject swordCollider;
    private Rigidbody swordRb;
    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");
    private static readonly int IsLightAttackingHash = Animator.StringToHash("isLightAttacking");
    private static readonly int IsHeavyAttackingHash = Animator.StringToHash("isHeavyAttacking");
    private static readonly int IsFallingHash = Animator.StringToHash("isFalling");
    private float horizontalInput;

    // Input flags
    private bool jumpRequested = false;
    private bool dodgeRequested = false;
    private bool lightAttackRequested = false;
    private bool heavyAttackRequested = false;

    // Awake() is guaranteed to run before any script runs Start()
    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();
        controls = new InputSystem_Actions();
        anim = GetComponent<Animator>();
        swordCollider = transform.Find("Sword").gameObject;
        swordRb = GetComponentInChildren<Rigidbody>();
        //swordCollider.SetActive(false);
        swordTrail.emitting = false;
        Vector3 playerSize = playerCollider.bounds.size;
        checkRadius = playerSize.x / 2f;
        checkDistance = playerSize.y / 1.8f;

        playerRb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    void Start()
    {
        swordLayer = LayerMask.NameToLayer("Sword");
        enemyLayer = LayerMask.NameToLayer("Enemy");
        Physics.IgnoreLayerCollision(swordLayer, enemyLayer, true);
    }

    // OnEnable() runs every time the object is enabled instead of just once like Start()
    void OnEnable()
    {
        controls.Player.Jump.performed += OnJumpTriggered;
        controls.Player.Dodge.performed += OnDodgeTriggered;
        controls.Player.Attack.performed += OnAttackTriggered;
        controls.Player.HeavyAttack.performed += OnHeavyAttackTriggered;
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Jump.performed -= OnJumpTriggered;
        controls.Player.Dodge.performed -= OnDodgeTriggered;
        controls.Player.Attack.performed -= OnAttackTriggered;
        controls.Player.HeavyAttack.performed -= OnHeavyAttackTriggered;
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
        if (Scoreboard.gameSession.enemyCount == 0 && EnemySpawner.spawnerCount == 0 && !Scoreboard.gameSession.endScreen)
        {
            // Player has won the game
            ObliterateSelf(true);
            Scoreboard.gameSession.gameOver(true);
        }
        
        
    }

    void FixedUpdate()
    {
        bool grounded = IsGrounded();
        if (grounded)
        {
            canDoubleJump = true;
            anim.SetBool(IsFallingHash, false);
            swordCollider.transform.localRotation = Quaternion.Euler(0f, 0f, 330f);
            swordCollider.transform.localPosition = new Vector3(0.7f, 0.4f, 0f);
        } else if (!isAttacking)
        {
            anim.SetBool(IsFallingHash, true);
            swordCollider.transform.localRotation = Quaternion.Euler(0f, 180f, 200f);
            swordCollider.transform.localPosition = new Vector3(0f, 0f, 0f);
            
            
        }
        float currentSpeedX = Math.Abs(playerRb.linearVelocity.x);
        float nextSpeedX = currentSpeedX;
        float currentSignX = currentSpeedX == 0 ? 0 : currentSpeedX/playerRb.linearVelocity.x;

        // Makes sure nothing weird happens with the Z-axis
        Vector3 currentPos = transform.position;
        transform.position = new Vector3(currentPos.x, currentPos.y, 0f);
        // Ensure proper walking anim
        if (currentSpeedX > 0 && !isAttacking && grounded)
        {
            anim.SetBool(IsWalkingHash, true);
            swordCollider.transform.localRotation = Quaternion.Euler(0f, 180f, 200f);
            swordCollider.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else if (!anim.GetBool(IsFallingHash))
        {
            anim.SetBool(IsWalkingHash, false);
            swordCollider.transform.localRotation = Quaternion.Euler(0f, 0f, 330f);
            swordCollider.transform.localPosition = new Vector3(0.7f, 0.4f, 0f);
        }
        if (!isAttacking)
        {
            if (currentSignX == -1f)
            {
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }
            else if (currentSignX == 1f)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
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
            if (grounded || canDoubleJump)
            {
                anim.SetTrigger("jump");
                playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, jumpForce, 0f);
                if (canDoubleJump)
                {
                    canDoubleJump = false;
                }
            }
            jumpRequested = false;
        }
        if (dodgeRequested)
        {
            if (horizontalInput != 0 && Time.time >= lastDodgeTime + dodgeCooldown)
            {
                anim.SetTrigger("dodge");
                audioSource.clip = playerDodgeSoundBite;
                audioSource.PlayOneShot(audioSource.clip);
                playerRb.linearVelocity = new Vector3(horizontalInput * moveSpeed * 3f, playerRb.linearVelocity.y, 0f);
                lastDodgeTime = Time.time;
                
            }
            dodgeRequested = false;
            
        }
        if (lightAttackRequested)
        {
            if (!isAttacking)
            {
                // Attack(light = true)
                StartCoroutine(Attack(true));

            }
            lightAttackRequested = false;
        }
        if (heavyAttackRequested)
        {
            if (!isAttacking)
            {
                StartCoroutine(Attack(false));
            }
            heavyAttackRequested = false;
        }
    }
    public virtual void TakeDamage(int dmg, Vector3 hitPos)
    {
        healthbar.TakeDamage(dmg);
        health -= dmg;
        DamagePopup popup = Instantiate(damagePopupPrefab, hitPos + Vector3.up * 0.5f, Quaternion.identity);
        popup.SetDamage(dmg);
        if (health <= 0){
            ObliterateSelf(false);
        }
        EnemyHitSoundMgr.Instance.PlayHitSound();
    }

    public virtual void ObliterateSelf(bool win)
    {
        GameObject soundObject = new GameObject("Player Death Sound");
        AudioSource source = soundObject.AddComponent<AudioSource>();
        if (!win)
        {
            source.clip = playerDeathSoundBite;
        }
        else
        {
            source.clip = playerWinSoundBite;
        }
        gameObject.SetActive(false);
        source.Play();
        Destroy(soundObject, playerDeathSoundBite.length);
        healthbarObject.SetActive(false);
        scoreCounterObject.SetActive(false);
        Camera.main.transform.position = new Vector3(0f, 0f, -10f);
        if (!win)
        {
            Scoreboard.gameSession.gameOver(false);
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
        if (ctx.performed)
        {
            lightAttackRequested = true;

        }
    }

    private void OnHeavyAttackTriggered(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            heavyAttackRequested = true;
        }
    }

    IEnumerator Attack(bool isLight)
    {
        // Get mouse pos to ensure attack is facing the right way
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseScreenPos.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 mouseGamePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        if (mouseGamePos.x > transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        }
        swordCollider.GetComponent<Sword>().BeginAttack(isLight);

        float currentAttackDuration = swingDuration;
        // Prevent the sword from colliding with enemies unless the player is attacking
        Physics.IgnoreLayerCollision(swordLayer, enemyLayer, false);
        isAttacking = true;
        playerRb.useGravity = false;
        if (playerRb.linearVelocity.y > 0f)
        {
            playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, 0.5f, 0f);
        }
        else
        {
            playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, -0.5f, 0f);

        }
        float oldMoveSpeed = moveSpeed;
        
        if (isLight)
        {
            audioSource.clip = lightAttackSoundBites[UnityEngine.Random.Range(0, lightAttackSoundBites.Count)];
            audioSource.PlayOneShot(audioSource.clip);
            attackQueue.Enqueue("light");
            anim.SetBool(IsLightAttackingHash, true);
            swordCollider.GetComponent<Sword>().damage = 15;
            moveSpeed = 1f;
        }
        else
        {
            audioSource.clip = heavyAttackSoundBites[UnityEngine.Random.Range(0, heavyAttackSoundBites.Count)];
            audioSource.PlayOneShot(audioSource.clip);
            attackQueue.Enqueue("heavy");
            anim.SetBool(IsHeavyAttackingHash, true);
            swordCollider.GetComponent<Sword>().damage = 25;
            currentAttackDuration *= 2;
            moveSpeed = 0.2f;
        }
        if (attackQueue.Count > 8)
        {
            attackQueue.Dequeue();
        }
        
        // Ensures the sword is in the proper position to begin swinging
        swordCollider.transform.localRotation = Quaternion.Euler(0f, 0f, 330f);
        swordCollider.transform.localPosition = new Vector3(0.7f, 0.4f, 0f);

        swordTrail.Clear();
        swordTrail.emitting = true;
        
        swordCollider.SetActive(true);
        float startAngle = swordAngle;
        float endAngle = swordAngle - swingArc;
        float elapsed = 0f;

        while (elapsed < currentAttackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed/currentAttackDuration;
            // Do linear interpolation to figure out where to rotate the sword on each frame
            float currentAngle = Mathf.Lerp(startAngle, endAngle, t);
            swordCollider.transform.localRotation = Quaternion.Euler(0, 0, currentAngle);
            yield return null;
        }

        swordTrail.emitting = false;
        swordTrail.Clear();
        if (isLight)
        {
            anim.SetBool(IsLightAttackingHash, false);
        }
        else
        {
            anim.SetBool(IsHeavyAttackingHash, false);
            
        }
        moveSpeed = oldMoveSpeed;
        isAttacking = false;
        playerRb.useGravity = true;
        swordCollider.GetComponent<Sword>().EndAttack();
        Physics.IgnoreLayerCollision(swordLayer, enemyLayer, true);
        //swordCollider.SetActive(false);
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

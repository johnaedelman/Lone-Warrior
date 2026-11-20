using System.Collections;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class HorseEnemy : Enemy
{
    private float jumpCooldown = 4f;
    private bool waitingToJump = false;
    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 100f;
        contactDamage = 10f;
        horizontalMoveSpeed = 7f;
    }


    void FixedUpdate()
    {
        if (player == null)
        {
            return;
        }
        Vector3 targetPos = player.position;

        if (!waitingToJump){
            StartCoroutine(JumpCooldown());
        }  
        
    }

    // Putting the jump cooldown on a coroutine so it doesn't block
    private IEnumerator JumpCooldown()
    {
        float direction = Mathf.Sign(player.position.x - rb.position.x);
        if (direction == 1)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        anim.SetBool(IsJumpingHash, true);
        yield return new WaitForSeconds(0.05f);
        
        
        yield return new WaitForSeconds(0.05f);
        rb.linearVelocity = new Vector3(horizontalMoveSpeed * direction, 8f, 0f);
        anim.SetBool(IsJumpingHash, false);
        waitingToJump = true;
        yield return new WaitForSeconds(jumpCooldown - 0.1f);
        waitingToJump = false;
        

    }

}

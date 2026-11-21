using UnityEngine;

public class SpiderEnemy : Enemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 60f;
        contactDamage = 5f;
        horizontalMoveSpeed = 3f;
        knockback = 8f;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (player == null)
        {
            return;
        }
        Vector3 targetPos = player.position;
        targetPos.y = rb.position.y;
        targetPos.z = rb.position.z;

        Vector3 nextPos = Vector3.MoveTowards(rb.position, targetPos, horizontalMoveSpeed*Time.fixedDeltaTime);
        rb.MovePosition(nextPos);
    
    }
}

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms.Impl;

public class Sword : MonoBehaviour
{
    public int damage = 10;
    private bool isAttacking = false;
    private bool lightAttack = false;
    [SerializeField] private BoxCollider selfCollider;

    private HashSet<Enemy> hitEnemies = new();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

     public void BeginAttack(bool isLight)
    {
        hitEnemies.Clear();
        isAttacking = true;
        lightAttack = isLight;
    }

    public void EndAttack()
    {
        isAttacking = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (!isAttacking)
            return;
        // Doing collision manually instead of with OnTriggerEnter because it doesn't sample fast enough to detect fast collisions

        Vector3 center = selfCollider.transform.TransformPoint(selfCollider.center);

        Vector3 halfExtents = Vector3.Scale(selfCollider.size * 0.5f, selfCollider.transform.lossyScale);

        Collider[] colliders = Physics.OverlapBox(center, halfExtents, selfCollider.transform.rotation);

        foreach (Collider collider in colliders)
        {
            Enemy enemy = collider.GetComponentInParent<Enemy>();

            if (enemy != null && hitEnemies.Add(enemy))
            {
                // Add 10 to score for each enemy hit by attack
                Scoreboard.gameSession.totalScore += 10;
                int sign = 1;
                if (enemy.transform.position.x < selfCollider.transform.position.x)
                {
                    sign = -1;
                }
                enemy.TakeDamage(damage, collider.ClosestPoint(center), sign, lightAttack);
            }
        }
    }
}

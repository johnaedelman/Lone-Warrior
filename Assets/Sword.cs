using UnityEngine;
using System.Collections.Generic;

public class Sword : MonoBehaviour
{
    public int damage = 10;
    private bool isAttacking = false;
    [SerializeField] private BoxCollider selfCollider;

    private HashSet<Enemy> hitEnemies = new();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
     public void BeginAttack()
    {
        hitEnemies.Clear();
        isAttacking = true;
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
                int sign = 1;
                if (enemy.transform.position.x < selfCollider.transform.position.x)
                {
                    sign = -1;
                }
                enemy.TakeDamage(damage, collider.ClosestPoint(center), sign);
            }
        }
    }
}

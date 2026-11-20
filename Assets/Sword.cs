using UnityEngine;
using System.Collections.Generic;

public class Sword : MonoBehaviour
{
    public int damage = 10;
    private HashSet<Enemy> hitEnemies = new HashSet<Enemy>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ouguh");
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy == null)
        {
            return;
        }
        // Returns true if add was successful
        if (hitEnemies.Add(enemy))
        {
            enemy.TakeDamage(damage);
        }

    }
}

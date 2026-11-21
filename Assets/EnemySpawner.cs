using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Enemy
{
    [SerializeField] List<Enemy> enemies = new();
    [SerializeField] float spawnDelay = 10f;
    [SerializeField] int numSpawners = 5;
    private float originalSpawnDelay;
    private float originalHealth;
    private float lastSpawn = 0f;
    static int spawnerCount;
    private List<float> enemyWeights;

    void Start()
    {
        spawnerCount += 1;
        health = 200f;
        contactDamage = 0f;
        horizontalMoveSpeed = 0f;
        originalSpawnDelay = spawnDelay;
        knockback = 0f;
        originalHealth = health;
        enemyWeights = new List<float>{0.3f, 0.7f};

        spawnEnemyWeighted(enemyWeights);
    }

    private void spawnEnemyWeighted(List<float> weights)
    {
        int choice = Random.Range(0, 100);
        int current = 0;
        for (int i = 0; i < weights.Count; i++)
        {
            if (choice < current + (weights[i] * 100)){
                Instantiate(enemies[i], transform.position, Quaternion.identity);
                lastSpawn = Time.time;
                return;
            }
            current += (int)(weights[i] * 100);
        }
        Debug.Log("Failed to spawn enemy");
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - lastSpawn > spawnDelay)
        {
            spawnEnemyWeighted(enemyWeights);
        }
        rb.linearVelocity = new Vector3(0f, 0f, 0f);
        // Decreases spawn delay as spawners are killed
        spawnDelay = originalSpawnDelay * (spawnerCount/(float)numSpawners);        
        

    }
    public override void ObliterateSelf()
    {
        Scoreboard.gameSession.enemyKills += 1;
        Scoreboard.gameSession.totalScore += 150;
        spawnerCount -= 1;
        Debug.Log(spawnerCount);
        Destroy(gameObject);
    }
}

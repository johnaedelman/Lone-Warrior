using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Enemy
{
    [SerializeField] List<Enemy> enemies = new();
    [SerializeField] float spawnDelay = 10f;
    [SerializeField] private AudioClip enemyDeathSoundBite;
    [SerializeField] int numSpawners = 5;
    [SerializeField] int enemyLimit = 40;
    private float originalSpawnDelay;
    private float originalHealth;
    private float lastSpawn = 0f;
    public static int spawnerCount;
    private List<float> enemyWeights;

    void Start()
    {
        spawnerCount = numSpawners;
        health = 200f;
        contactDamage = 0f;
        horizontalMoveSpeed = 0f;
        originalSpawnDelay = spawnDelay;
        knockback = 0f;
        originalHealth = health;
        enemyWeights = new List<float>{0.3f, 0.7f};

        spawnEnemyWeighted(enemyWeights);
    }

    // Prefer spawning spiders over horses since the horses are beefier
    private void spawnEnemyWeighted(List<float> weights)
    {
        int choice = Random.Range(0, 100);
        int current = 0;
        for (int i = 0; i < weights.Count; i++)
        {
            if (choice < current + (weights[i] * 100)){
                Scoreboard.gameSession.enemyCount += 1;
                Instantiate(enemies[i], transform.position, Quaternion.identity);
                lastSpawn = Time.time;
                return;
            }
            current += (int)(weights[i] * 100);
        }
        Debug.Log("Failed to spawn enemy");
    }

    void Update()
    {
        if (Time.time - lastSpawn > spawnDelay && Scoreboard.gameSession.enemyCount < enemyLimit)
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
        GameObject soundObject = new GameObject("Enemy Death Sound");
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = enemyDeathSoundBite;
        source.Play();
        Destroy(soundObject, enemyDeathSoundBite.length);
        Destroy(gameObject);
    }
}

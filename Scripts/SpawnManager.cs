using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public List<GameObject> enemyPrefabs; 

    [Header("Spawn Settings")]
    public float startDelay = 2.0f;
    public float spawnDistance = 10f; 

    [Header("Difficulty Scaling")]
    public float startSpawnInterval = 2.0f; 
    public float minSpawnInterval = 0.5f;   
    public float difficultyMultiplier = 0.1f; 
    
    private Transform playerTransform;
    private float timeElapsed = 0f;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        
        StartCoroutine(SpawnEnemyRoutine());
    }

    void Update()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        timeElapsed += Time.deltaTime;
    }

    IEnumerator SpawnEnemyRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            if (playerTransform != null && enemyPrefabs.Count > 0)
            {
                SpawnEnemyAroundPlayer();
            }

            float reduction = (timeElapsed / 60f) * 0.5f; 
            float currentInterval = Mathf.Clamp(startSpawnInterval - reduction, minSpawnInterval, startSpawnInterval);

            yield return new WaitForSeconds(currentInterval);
        }
    }

    void SpawnEnemyAroundPlayer()
    {
        float randomAngle = Random.Range(0f, 360f);
        Vector2 direction = new Vector2(
            Mathf.Cos(randomAngle * Mathf.Deg2Rad),
            Mathf.Sin(randomAngle * Mathf.Deg2Rad)
        );
        
        Vector3 spawnPos = playerTransform.position + (Vector3)(direction * spawnDistance);

        int randomIndex = Random.Range(0, enemyPrefabs.Count);
        GameObject selectedPrefab = enemyPrefabs[randomIndex];

        GameObject enemy = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);

        ApplyDifficultyScaling(enemy);
    }

    // *** จุดที่แก้ไข ***
    void ApplyDifficultyScaling(GameObject enemy)
    {
        float statMultiplier = 1f + (timeElapsed / 60f) * difficultyMultiplier;

        // 1. EnemyController (ตัวธรรมดา)
        EnemyController normal = enemy.GetComponent<EnemyController>();
        if (normal != null)
        {
            normal.maxHealth = Mathf.RoundToInt(normal.maxHealth * statMultiplier);
            normal.currentHealth = normal.maxHealth;
            // แก้จาก .damage เป็น .contactDamage และแปลงเป็น int
            normal.contactDamage = Mathf.RoundToInt(normal.contactDamage * statMultiplier);
        }

        // 2. ShootingEnemyController (ตัวยิง)
        ShootingEnemyController shooter = enemy.GetComponent<ShootingEnemyController>();
        if (shooter != null)
        {
            shooter.maxHealth = Mathf.RoundToInt(shooter.maxHealth * statMultiplier);
            shooter.currentHealth = shooter.maxHealth;
            // ShootingEnemy อาจจะเพิ่มดาเมจชนด้วยก็ได้
            shooter.contactDamage = Mathf.RoundToInt(shooter.contactDamage * statMultiplier);
        }

        // 3. ChargingEnemyController (ตัวพุ่งชน)
        ChargingEnemyController charger = enemy.GetComponent<ChargingEnemyController>();
        if (charger != null)
        {
            charger.maxHealth = Mathf.RoundToInt(charger.maxHealth * statMultiplier);
            charger.currentHealth = charger.maxHealth;
            // แก้จาก .damage เป็น .contactDamage และแปลงเป็น int
            charger.contactDamage = Mathf.RoundToInt(charger.contactDamage * statMultiplier);
        }
    }
}
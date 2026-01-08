using UnityEngine;
using System.Collections;

public class ShootingEnemyController : MonoBehaviour
{
    // === HEALTH & DAMAGE ===
    [Header("Stats")]
    public float maxHealth = 30f;
    
    // *** แก้ไข 1: ซ่อนใน Inspector แต่เปิด Public ให้ Spawner มองเห็น ***
    [HideInInspector] public float currentHealth; 
    
    public int contactDamage = 10;
    public int scoreValue = 300; 

    // === SETTINGS ===
    [Header("Settings")]
    public GameObject enemyBulletPrefab;
    public Transform muzzlePoint;
    public float fireRate = 2f;
    public float moveSpeed = 0.8f;
    public float stoppingDistance = 5f;
    public float retreatDistance = 3f;
    public float rotationSpeed = 500f;

    // === VISUAL EFFECTS ===
    [Header("Visual Effects")]
    public GameObject deathEffectPrefab;
    
    // *** เพิ่ม: ตัวแปรสำหรับ Effect ตอนโดนยิง ***
    public int flashCount = 2;
    public float flashInterval = 0.05f;

    // === EXPLOSION ON DEATH ===
    [Header("Explosion Bullets On Death")]
    public int explosionBulletCount = 12;
    public float explosionBulletSpeed = 6f;

    // === PRIVATE VARIABLES ===
    private float nextFireTime;
    private Transform playerTransform;
    private Animator animator; 
    private SpriteRenderer sr; // เพิ่มสำหรับเปลี่ยนสี

    void Start()
    {
        // ถ้า Spawner ยังไม่ได้กำหนดค่ามา ให้ใช้ค่าเริ่มต้น
        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // หา SpriteRenderer เพื่อทำ Effect กระพริบ
        sr = GetComponent<SpriteRenderer>();

        nextFireTime = Time.time + fireRate;
    }

    void Update()
    {
        if (playerTransform != null)
        {
            // 1. คำนวณระยะห่าง
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            // 2. หันหน้าหาผู้เล่น
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // 3. เคลื่อนที่ (AI: เข้าหา / หยุดยิง / ถอยหนี)
            if (distanceToPlayer > stoppingDistance)
            {
                transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
            }
            else if (distanceToPlayer < retreatDistance)
            {
                transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
            }

            // 4. ยิง
            if (Time.time > nextFireTime && distanceToPlayer <= stoppingDistance + 1f)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void Shoot()
    {
        if (enemyBulletPrefab != null && muzzlePoint != null)
        {
            Instantiate(enemyBulletPrefab, muzzlePoint.position, muzzlePoint.rotation);
        }
    }
    
    // ฟังก์ชันรับดาเมจ
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        if (animator != null)
        {
            animator.SetTrigger("IsHit_Trigger");
        }

        // *** เพิ่ม: สั่งกระพริบเมื่อโดนยิง ***
        StartCoroutine(HitFlashRoutine());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Coroutine กระพริบแดง
    IEnumerator HitFlashRoutine()
    {
        for (int i = 0; i < flashCount; i++)
        {
            if (sr != null) sr.color = Color.red;
            yield return new WaitForSeconds(flashInterval);
            if (sr != null) sr.color = Color.white;
            yield return new WaitForSeconds(flashInterval);
        }
    }

    // *** ลบ OnTriggerEnter2D ที่เช็ค PlayerBullet ออก ***
    // เพราะ BulletController ของเราจัดการเรียก TakeDamage ให้อยู่แล้ว
    // ใส่ไว้ซ้ำกันจะทำให้โดนดาเมจ 2 เด้ง

    void OnCollisionEnter2D(Collision2D collision)
    {
        // ชนตัวผู้เล่น ให้ผู้เล่นเจ็บ แล้วตัวเองตาย
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(contactDamage);
            }
            Die(); 
        }
    }
    
    void Die()
    {
        // 1. เพิ่มคะแนน
        if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);

        // 2. จัดการ Effect ระเบิด
        if (deathEffectPrefab != null)
        {
            Vector3 effectPos = new Vector3(transform.position.x, transform.position.y, -2f);
            GameObject effect = Instantiate(deathEffectPrefab, effectPos, Quaternion.identity);
            Destroy(effect, 0.5f); 
        }

        // 3. ระเบิดกระสุนกระจาย (Death Rattle)
        ExplodeBullets();

        // 4. ทำลายตัวศัตรู
        Destroy(gameObject);
    }

    void ExplodeBullets()
    {
        if (enemyBulletPrefab == null) return;
        
        for (int i = 0; i < explosionBulletCount; i++)
        {
            float angle = i * (360f / explosionBulletCount);
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Quaternion rot = Quaternion.Euler(0f, 0f, angle);
            
            GameObject bullet = Instantiate(enemyBulletPrefab, transform.position, rot);
            
            // เช็ค Unity Version สำหรับการใช้ Velocity
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // ถ้าใช้ Unity 6 ใช้ linearVelocity
                // ถ้าใช้ Unity 2022/2023 ใช้ velocity
                rb.velocity = dir * explosionBulletSpeed; 
                // rb.linearVelocity = dir * explosionBulletSpeed; // เลือกใช้บรรทัดนี้ถ้าใช้ Unity 6
            }
        }
    }
}
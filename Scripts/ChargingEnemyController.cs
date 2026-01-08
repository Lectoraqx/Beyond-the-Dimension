using UnityEngine;
using System.Collections;

public class ChargingEnemyController : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float maxHealth = 20f;
    
    // *** แก้ไข 1: เปิด Public ให้ Spawner มองเห็น (แต่ซ่อนใน Inspector) ***
    [HideInInspector] public float currentHealth; 
    
    public int contactDamage = 20;
    public int scoreValue = 200;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;

    [Header("Dash Settings")]
    public float dashRange = 6f;
    public float chargeTime = 1.0f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.5f;
    public float dashCooldown = 2.0f;

    [Header("Visual & Effects")]
    public SpriteRenderer spriteRenderer;
    public GameObject deathEffectPrefab;

    [Header("Hit Reaction Settings")]
    public float hitStunDuration = 0.1f; 
    public Color damageFlashColor = new Color(1f, 0.5f, 0.5f, 1f); // สีแดงอ่อนๆ

    // State Machine
    private enum State { Chasing, Charging, Dashing, Cooldown }
    private State currentState = State.Chasing;

    private Transform playerTransform;
    private Vector3 dashDirection;
    
    private Animator anim; 
    private bool isHit = false; 

    void Start()
    {
        // ถ้า Spawner ยังไม่ได้กำหนดค่ามา ให้ใช้ค่าเริ่มต้น
        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>(); 

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // *** ถ้าโดนยิง ให้หยุดการทำงานทุกอย่าง (ชะงัก) ***
        if (isHit) return; 

        // State Machine Logic
        switch (currentState)
        {
            case State.Chasing:
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                HandleChasing(distance);
                HandleRotation(); // หมุนหาผู้เล่นเฉพาะตอนวิ่งไล่
                break;

            case State.Charging:
                HandleRotation(); // หมุนหาผู้เล่นได้อยู่ตอนชาร์จ (เพื่อให้พุ่งแม่นๆ)
                break;

            case State.Dashing:
                // พุ่งไปข้างหน้าอย่างเดียว ไม่หมุนแล้ว
                transform.Translate(dashDirection * dashSpeed * Time.deltaTime, Space.World);
                break;

            case State.Cooldown:
                HandleRotation(); // หมุนรอได้
                break;
        }
    }

    void HandleChasing(float distance)
    {
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);
        
        if (distance <= dashRange)
        {
            StartCoroutine(StartDashAttack());
        }
    }

    void HandleRotation()
    {
        if (playerTransform == null) return;
        Vector3 direction = playerTransform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f; 
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    IEnumerator StartDashAttack()
    {
        currentState = State.Charging;
        spriteRenderer.color = Color.red; // เปลี่ยนเป็นสีแดงเตือน
        
        yield return new WaitForSeconds(chargeTime);

        // ก่อนพุ่ง เช็คอีกทีว่าโดน Stun อยู่ไหม (เผื่อโดนยิงตอนชาร์จพอดี)
        while (isHit) yield return null; 

        currentState = State.Dashing;
        spriteRenderer.color = Color.white; // คืนสีเดิม
        dashDirection = transform.up; // ล็อคทิศทาง
        
        yield return new WaitForSeconds(dashDuration);

        currentState = State.Cooldown;
        yield return new WaitForSeconds(dashCooldown);

        currentState = State.Chasing;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth > 0)
        {
            // ถ้า Coroutine เก่ายังรันอยู่ ให้หยุดก่อนแล้วเริ่มใหม่ (กัน Flash ค้าง)
            StopCoroutine("PlayHitReaction");
            StartCoroutine("PlayHitReaction");
        }
        else
        {
            Die();
        }
    }
    
    IEnumerator PlayHitReaction()
    {
        isHit = true; 

        if (anim != null) anim.SetTrigger("IsHit_Trigger");

        // เปลี่ยนสีแวบ
        Color originalColor = (currentState == State.Charging) ? Color.red : Color.white;
        spriteRenderer.color = damageFlashColor; 

        yield return new WaitForSeconds(hitStunDuration); 

        // คืนสีตามสถานะ (ถ้ากำลังชาร์จอยู่ต้องกลับเป็นแดง ถ้าไม่ก็ขาว)
        spriteRenderer.color = (currentState == State.Charging) ? Color.red : Color.white;
        
        isHit = false;
    }

    void Die()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);

        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null) player.TakeDamage(contactDamage);
            Die();
        }
        // ไม่ต้องเช็ค PlayerBullet แล้ว เพราะ BulletController จัดการให้
    }
}
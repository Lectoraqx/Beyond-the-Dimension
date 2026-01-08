using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Status")]
    public float maxHealth = 10f; 
    
    [HideInInspector] public float currentHealth; 

    public float enemySpeed = 3f;
    public int contactDamage = 10;

    // *** เพิ่มส่วนนี้: ช่องกำหนดคะแนน ***
    [Header("Score Reward")]
    public int scoreValue = 100; // กำหนดค่าเริ่มต้นเป็น 100 (ไปแก้ใน Inspector ได้)

    [Header("Hit Effect")]
    public float stunDuration = 0.15f;    
    public float knockbackDistance = 0.15f; 
    public int flashCount = 2;            
    public float flashInterval = 0.05f;   

    [Header("Visual Effects")]
    public GameObject deathEffectPrefab; 

    private Transform playerTransform;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isStunned = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr   = GetComponent<SpriteRenderer>();

        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (isStunned) return; 

        if (playerTransform != null)
        {
            Vector3 dir = (playerTransform.position - transform.position).normalized;
            transform.Translate(dir * enemySpeed * Time.deltaTime, Space.World);
        }
    }

    public void TakeDamage(float damage)
    {
        if (anim != null)
        {
            anim.SetTrigger("IsHit_Trigger");
        }

        StartCoroutine(HitEffect());

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator HitEffect()
    {
        isStunned = true;

        if (playerTransform != null)
        {
            Vector3 awayFromPlayer = (transform.position - playerTransform.position).normalized;
            transform.position += awayFromPlayer * knockbackDistance;
        }

        for (int i = 0; i < flashCount; i++)
        {
            if (sr != null) sr.color = Color.red;
            yield return new WaitForSeconds(flashInterval);

            if (sr != null) sr.color = Color.white;
            yield return new WaitForSeconds(flashInterval);
        }

        yield return new WaitForSeconds(stunDuration);
        isStunned = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(contactDamage);
            }

            Die();
        }
    }

    void Die()
    {
        if (GameManager.Instance != null)
        {
            // *** แก้ไขตรงนี้: ใช้ค่าจากตัวแปร scoreValue แทนเลข 100 ***
            GameManager.Instance.AddScore(scoreValue);
        }

        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
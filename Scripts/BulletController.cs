using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 25f; 
    
    // === แก้ไขจุดที่ 1: เปลี่ยนชื่อจาก damageAmount เป็น damage ===
    // และเปลี่ยนเป็น int เพื่อให้ตรงกับ PlayerMovement ที่ส่งค่ามาเป็น int
    public int damage = 35; 

    public float lifetime = 5f;

    [Header("Hit Effects")]
    public GameObject hitEffectEnemy;        
    public GameObject hitEffectEnemyBullet;  

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = transform.up * speed; 
        }

        gameObject.tag = "PlayerBullet";
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // =============== ชนกระสุนศัตรู ===============
        if (other.CompareTag("EnemyBullet"))
        {
            SpawnHitEffect(hitEffectEnemyBullet, other.transform.position);
            Destroy(other.gameObject);
            Destroy(gameObject);
            return;
        }

        // =============== ชนศัตรู (Tag "Enemy") ===============
        if (other.CompareTag("Enemy"))
        {
            // ดึง Script ของศัตรูทุกประเภท
            EnemyController enemy = other.GetComponent<EnemyController>(); 
            ShootingEnemyController enemyShooting = other.GetComponent<ShootingEnemyController>();
            ChargingEnemyController enemyCharging = other.GetComponent<ChargingEnemyController>();

            bool hit = false; 

            // --- กรณีชนศัตรูตัวปกติ ---
            if (enemy != null)
            {
                // === แก้ไขจุดที่ 2: ส่งค่า damage แทน damageAmount ===
                enemy.TakeDamage(damage);
                hit = true;
            }
            // --- กรณีชนศัตรูตัวยิง ---
            else if (enemyShooting != null)
            {
                enemyShooting.TakeDamage(damage); // แก้ตรงนี้ด้วย
                hit = true;
            }
            // --- กรณีชนศัตรูตัวพุ่งชน ---
            else if (enemyCharging != null)
            {
                enemyCharging.TakeDamage(damage); // แก้ตรงนี้ด้วย
                hit = true;
            }

            // ถ้าชนโดนตัวอะไรสักอย่าง ให้แสดง Effect และทำลายกระสุน
            if (hit)
            {
                SpawnHitEffect(hitEffectEnemy, other.bounds.center);   
                Destroy(gameObject);
            }
        }

        // =============== ชนขอบเขต ===============
        if (other.CompareTag("Boundary"))
        {
            Destroy(gameObject);
        }
    }

    // ================= ฟังก์ชันสร้าง FX =================
    private void SpawnHitEffect(GameObject fxPrefab, Vector3 pos)
    {
        if (fxPrefab == null) return;
        Instantiate(fxPrefab, pos, Quaternion.identity);
    }
}
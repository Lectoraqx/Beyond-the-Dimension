using UnityEngine;

public class EnemyBulletController : MonoBehaviour
{
    // ตัวแปรที่ปรับได้ใน Inspector
    public float bulletSpeed = 5f;
    public int damageAmount = 1; // จำนวนความเสียหายที่กระสุนทำต่อผู้เล่น

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // 1. ค้นหาผู้เล่น
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // 2. คำนวณทิศทางจากกระสุนไปยังผู้เล่น
            Vector2 direction = (player.transform.position - transform.position).normalized;
            
            // 3. กำหนดความเร็วให้กระสุนพุ่งไปหาผู้เล่น (ใช้ linearVelocity เพื่อแก้ Warning)
            rb.linearVelocity = direction * bulletSpeed;

            // 4. หมุน Sprite กระสุน
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f; 
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            // หากไม่พบผู้เล่น ให้ทำลายกระสุนทันที
            Destroy(gameObject);
        }

        // ทำลายตัวเองหลังจาก 5 วินาที
        Destroy(gameObject, 5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ===============================================================
        // *** 1. Logic ใหม่: ชนกับกระสุนของผู้เล่น ***
        // ===============================================================
        if (other.CompareTag("PlayerBullet")) 
        {
            // ทำลายกระสุนศัตรูทันทีเมื่อชนกับกระสุนผู้เล่น
            // Note: กระสุนผู้เล่นจะทำลายตัวเองใน BulletController.cs อยู่แล้ว
            Destroy(gameObject); 
            return; // ออกจากฟังก์ชัน
        }
        
        // ===============================================================
        // 2. กระสุนศัตรูชนกับผู้เล่น (Tag: "Player")
        // ===============================================================
        if (other.CompareTag("Player"))
        {
            // ทำดาเมจกับผู้เล่น
            PlayerMovement playerHealth = other.GetComponent<PlayerMovement>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
            }
            
            // ทำลายกระสุน
            Destroy(gameObject); 
        }
    }
}
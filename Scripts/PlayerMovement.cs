using UnityEngine;
using UnityEngine.UI; 
using System.Collections; 
using UnityEngine.SceneManagement; 

public class PlayerMovement : MonoBehaviour
{
    // ==========================================================
    // 1. ส่วน UPGRADE SYSTEM
    // ==========================================================
    [Header("Upgrade Levels (Max 5)")] 
    public int speedLevel = 0;
    public int sizeLevel = 0;
    public int countLevel = 0;
    [Header("New Abilities")]
    public int critLevel = 0;
    public int armorLevel = 0;
    public int dashCoolLevel = 0;

    [Header("Bullet Prefab System")]
    public GameObject[] bulletPrefabs; 
    private int currentPrefabIndex = 0; 

    [Header("Base Stats")]
    public float baseBulletSpeed = 10f;
    public float baseBulletSize = 1f;
    public float baseFireRate = 0.5f; 
    // public int baseBulletDamage = 10; // <--- ลบบรรทัดนี้ทิ้ง หรือไม่ต้องสนใจมันแล้ว

    [Header("General Settings")]
    public float speed = 5.0f; 
    public Transform muzzlePoint;        
    public float fireRate = 0.5f;        
    
    // ==========================================================
    // 2. ส่วน EFFECT & AUDIO
    // ==========================================================
    [Header("Hit Effects")]
    public CameraShake cameraShake;    
    public float shakeDuration = 0.2f;
    public float shakeMagnitude = 0.2f;
    public int flashCount = 3;         
    public float flashInterval = 0.1f; 

    [Header("Audio Settings")] 
    public AudioSource audioSource; 
    public AudioClip shootSound;    
    public AudioClip damageSound;   

    // ==========================================================
    // 3. ส่วน HEALTH & DASH
    // ==========================================================
    [Header("Health System")]
    public int maxHealth = 100;
    private float currentHealth; 
    public float healthRegenRate = 5f;      
    public float regenDelayTime = 2f;       
    private float lastDamageTime;           

    [Header("Dash System")]
    public float dashSpeed = 15f;           
    public float dashDuration = 0.15f;      
    public float dashCost = 30f;            
    public float baseDashRechargeRate = 10f; 
    public float maxDashGauge = 100f;       
    private float currentDashGauge;          
    private bool isDashing = false;         
    private Vector3 dashDirection;          

    [Header("UI References")]
    public Image healthBarFill; 
    public Image dashBarFill; 

    // ตัวแปรภายใน
    private int playerLayer;
    private int enemyLayer;
    private float nextFire = 0.0f;     
    private SpriteRenderer spriteRenderer; 
    private bool isInvincible = false;     

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (cameraShake == null && Camera.main != null)
        {
            cameraShake = Camera.main.GetComponent<CameraShake>();
        }

        currentHealth = maxHealth; 
        UpdateHealthBar(); 
        currentDashGauge = maxDashGauge;
        UpdateDashBar(); 

        lastDamageTime = Time.time; 
        playerLayer = gameObject.layer; 
        enemyLayer = LayerMask.NameToLayer("Enemy"); 

        if (bulletPrefabs.Length == 0)
        {
             Debug.LogError("กรุณาใส่ Prefab กระสุนอย่างน้อย 1 ตัวในช่อง Bullet Prefabs ที่ตัว Player!");
        }
    }

    void Update()
    {
        RegenerateHealth(); 
        RechargeDashGauge();

        if (Input.GetKeyDown(KeyCode.Space) && !isDashing) 
        {
            TryDash();
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        
        if (isDashing)
        {
            transform.Translate(dashDirection * dashSpeed * Time.deltaTime, Space.World);
        }
        else
        {
            transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime, Space.World);
            transform.Translate(Vector3.up * verticalInput * speed * Time.deltaTime, Space.World);
        }
        
        if(Camera.main != null)
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 directionToMouse = mouseWorldPosition - transform.position;
            float angle = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        }
        
        if (Time.time > nextFire) 
        {
            nextFire = Time.time + fireRate;
            Shoot(); 
        }
    }

    // ==========================================================
    // 4. ฟังก์ชันยิงปืน (แก้ไขเรื่องดาเมจ)
    // ==========================================================
    void Shoot()
    {
        if (bulletPrefabs.Length == 0 || muzzlePoint == null) return;

        if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);

        // คำนวณค่าต่างๆ (ยกเว้นดาเมจ เราจะใช้ของกระสุนเอง)
        float currentSpeed = baseBulletSpeed + (speedLevel * 5f); 
        float currentSize = baseBulletSize + (sizeLevel * 0.5f);  
        int bulletCount = 1 + countLevel;                         

        float spreadAngle = 15f; 
        float startAngle = -((bulletCount - 1) * spreadAngle) / 2f;

        // สุ่มโอกาสคริติคอล
        bool isCritical = Random.value < (critLevel * 0.1f); 

        // เลือก Prefab
        GameObject prefabToUse = bulletPrefabs[currentPrefabIndex];
        if (prefabToUse == null)
        {
             if(bulletPrefabs[0] != null) prefabToUse = bulletPrefabs[0]; 
             else return; 
        }

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + (i * spreadAngle);
            Quaternion rotation = transform.rotation * Quaternion.Euler(0, 0, angle);

            GameObject bullet = Instantiate(prefabToUse, muzzlePoint.position, rotation);
            
            // ปรับขนาด
            bullet.transform.localScale = new Vector3(currentSize, currentSize, 1f);

            SpriteRenderer bulletSR = bullet.GetComponent<SpriteRenderer>();
            if (isCritical) 
            {
                if(bulletSR != null) bulletSR.color = Color.red; // สีแดงเมื่อคริ
                bullet.transform.localScale *= 1.2f; // ใหญ่ขึ้นเมื่อคริ
            }

            // ตั้งค่ากระสุน
            BulletController bc = bullet.GetComponent<BulletController>();
            if (bc != null)
            {
                bc.speed = currentSpeed;

                // *** จุดสำคัญที่แก้ไข ***
                // เราจะไม่สั่ง bc.damage = ค่าคงที่ แล้ว
                // แต่จะปล่อยให้มันใช้ค่าเดิมจาก Prefab (เช่น 30)
                // แล้วคูณ 2 เฉพาะตอนติดคริติคอลเท่านั้น
                
                if (isCritical)
                {
                    bc.damage *= 2; // คูณ 2 จากดาเมจเดิมของกระสุน
                }
            }
        }
    }

    // ==========================================================
    // 5. ส่วนอื่นๆ (Upgrade / Damage / Dash) คงเดิม
    // ==========================================================
    public void UpgradeStat(string type)
    {
        if (type == "Speed" && speedLevel < 5) speedLevel++;
        if (type == "Size" && sizeLevel < 5) sizeLevel++;
        if (type == "Count" && countLevel < 5) countLevel++;
        if (type == "Crit" && critLevel < 5) critLevel++;
        if (type == "Armor" && armorLevel < 5) armorLevel++;
        if (type == "DashCool" && dashCoolLevel < 5) dashCoolLevel++;

        if (type == "Skin")
        {
            if (bulletPrefabs.Length > 1) 
            {
                currentPrefabIndex++;
                if (currentPrefabIndex >= bulletPrefabs.Length) currentPrefabIndex = 0;
            }
        }
        
        Debug.Log($"Upgraded {type}!");
    }

    public void TakeDamage(int damage)
    {
        if (isDashing || isInvincible) return;
        int damageReduction = armorLevel * 2; 
        int finalDamage = Mathf.Max(1, damage - damageReduction);
        lastDamageTime = Time.time; 
        currentHealth -= finalDamage; 
        UpdateHealthBar(); 
        if (audioSource != null && damageSound != null) audioSource.PlayOneShot(damageSound);
        if (cameraShake != null) cameraShake.TriggerShake(shakeDuration, shakeMagnitude);
        StartCoroutine(FlashRoutine());
        if (currentHealth <= 0) Die();
    }

    private IEnumerator FlashRoutine()
    {
        isInvincible = true; 
        for (int i = 0; i < flashCount; i++)
        {
            if(spriteRenderer) spriteRenderer.color = new Color(1, 1, 1, 0.2f);
            yield return new WaitForSeconds(flashInterval);
            if(spriteRenderer) spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashInterval);
        }
        isInvincible = false;
    }

    private void RegenerateHealth()
    {
        if (currentHealth < maxHealth && Time.time >= lastDamageTime + regenDelayTime)
        {
            currentHealth += healthRegenRate * Time.deltaTime; 
            currentHealth = Mathf.Clamp(currentHealth, 0f, (float)maxHealth); 
            UpdateHealthBar(); 
        }
    }

    private void RechargeDashGauge()
    {
        if (currentDashGauge < maxDashGauge)
        {
            float currentRechargeRate = baseDashRechargeRate + (dashCoolLevel * 3f);
            currentDashGauge += currentRechargeRate * Time.deltaTime;
            currentDashGauge = Mathf.Clamp(currentDashGauge, 0, maxDashGauge);
            UpdateDashBar();
        }
    }

    private void TryDash()
    {
        if (currentDashGauge >= dashCost)
        {
            currentDashGauge -= dashCost;
            UpdateDashBar();
            float horizontalInput = Input.GetAxisRaw("Horizontal"); 
            float verticalInput = Input.GetAxisRaw("Vertical");
            if (horizontalInput == 0 && verticalInput == 0) dashDirection = transform.up; 
            else dashDirection = new Vector3(horizontalInput, verticalInput, 0).normalized;
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        if (enemyLayer != -1 && playerLayer != -1) Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true); 
        yield return new WaitForSeconds(dashDuration);
        if (enemyLayer != -1 && playerLayer != -1) Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false); 
        isDashing = false;
    }

    private void UpdateDashBar()
    {
        if (dashBarFill != null) dashBarFill.fillAmount = currentDashGauge / maxDashGauge;
    }
    
    private void UpdateHealthBar()
    {
        if (healthBarFill != null) healthBarFill.fillAmount = currentHealth / (float)maxHealth; 
    }

    private void Die()
    {
        if (GameManager.Instance != null) GameManager.Instance.GameOver();
        if (cameraShake != null) cameraShake.TriggerShake(0.5f, 0.5f);
        Destroy(gameObject); 
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage(10); 
            Destroy(other.gameObject); 
        }
        else if (other.CompareTag("Enemy"))
        {
            TakeDamage(20); 
        }
    }
}
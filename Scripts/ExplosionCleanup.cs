using UnityEngine;

public class ExplosionCleanup : MonoBehaviour
{
    // เวลาที่จะให้แสดงอนิเมชั่นก่อนทำลายตัวเอง
    // **สำคัญ: ต้องตั้งค่านี้ใน Inspector ให้เท่ากับความยาวของ Animation ของคุณ**
    public float animationDuration = 0.5f; // ตัวอย่าง: ถ้าอนิเมชั่นยาว 0.5 วิ

    void Start()
    {
        // สั่งให้ทำลาย GameObject นี้หลังจากเวลาผ่านไปตามที่กำหนด
        Destroy(gameObject, animationDuration);
    }
}
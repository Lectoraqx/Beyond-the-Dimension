using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private Vector3 initialPosition;
    private bool isShaking = false; // เพิ่มตัวแปรเช็คสถานะ

    void Awake()
    {
        // ลบ initialPosition ในนี้ออก เพราะเราจะไปเก็บตอนสั่ง Shake แทน
    }

    public void TriggerShake(float duration, float magnitude)
    {
        // แก้ไข: เก็บตำแหน่งปัจจุบันเป็นจุดอ้างอิง "เฉพาะเมื่อยังไม่สั่น"
        // ถ้ากำลังสั่นอยู่แล้วโดนยิงซ้ำ เราจะไม่เก็บค่าใหม่ เพื่อป้องกันตำแหน่งเพี้ยน (Drift)
        if (!isShaking)
        {
            initialPosition = transform.localPosition;
        }

        StopAllCoroutines();
        StartCoroutine(Shake(duration, magnitude));
    }

    private IEnumerator Shake(float duration, float magnitude)
    {
        isShaking = true; // เริ่มสถานะสั่น
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // สั่นโดยอ้างอิงจาก initialPosition ที่เพิ่งเก็บมาล่าสุด
            transform.localPosition = new Vector3(initialPosition.x + x, initialPosition.y + y, initialPosition.z);

            elapsed += Time.unscaledDeltaTime; 
            
            yield return null;
        }

        // คืนค่าตำแหน่งเดิม
        transform.localPosition = initialPosition;
        isShaking = false; // จบสถานะสั่น
    }

    public void StopShake()
    {
        StopAllCoroutines();
        // ต้องเช็คก่อนคืนค่า เพื่อกันบั๊ก
        if(isShaking) 
        {
            transform.localPosition = initialPosition;
            isShaking = false;
        }
    }
}
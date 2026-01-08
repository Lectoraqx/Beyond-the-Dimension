using UnityEngine;

public class FX_RangeDestroy : MonoBehaviour
{
    [Header("Settings")]
    public float destroyDelay = 0.3f; // เวลาที่จะให้แสดงผลก่อนหายไป (วินาที)

    void Start()
    {
        // สั่งทำลายตัวเองอัตโนมัติเมื่อเวลาผ่านไปตามที่กำหนด
        Destroy(gameObject, destroyDelay);
    }
}
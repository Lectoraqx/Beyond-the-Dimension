using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // ลาก GameObject Player มาใส่ใน Inspector
    public Transform target; 
    
    // ระยะห่างที่กล้องจะอยู่จากยานผู้เล่น (ปกติใช้ค่าเดิมของกล้อง)
    public Vector3 offset; 

    // Smoothness (ถ้าต้องการให้การติดตามนุ่มนวล)
    public float smoothSpeed = 0.125f; // ค่าที่น้อยลงจะทำให้ตามช้าและนุ่มนวลขึ้น

    void Start()
    {
        // กำหนดให้ offset เป็นระยะห่างเริ่มต้นระหว่างกล้องกับเป้าหมาย
        // กล้อง 2D ส่วนใหญ่อยู่ที่ Z = -10 เสมอ
        offset = new Vector3(0, 0, transform.position.z);
    }

    // ใช้ LateUpdate() เพื่อให้การเคลื่อนที่ของกล้องเกิดขึ้นหลังจากที่ยานผู้เล่นเคลื่อนที่แล้ว
    void LateUpdate()
    {
        // ตรวจสอบว่าได้ลากเป้าหมาย (Player) มาใส่ใน Inspector แล้วหรือยัง
        if (target == null)
        {
            // Debug.LogError("Target (Player) not assigned to CameraFollow script!");
            return;
        }

        // 1. คำนวณตำแหน่งที่กล้องควรจะอยู่ (ตามตำแหน่งของยานผู้เล่น + offset)
        Vector3 desiredPosition = target.position + offset;
        
        // 2. ทำให้การติดตามนุ่มนวล (ใช้ Lerp)
        // Lerp จะเลื่อนตำแหน่งปัจจุบัน (transform.position) ไปยัง desiredPosition อย่างช้า ๆ
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        
        // 3. กำหนดตำแหน่งใหม่ให้กับกล้อง
        transform.position = smoothedPosition;

        // ไม่ต้องยุ่งกับการหมุน (rotation) เพราะกล้อง 2D ไม่หมุน
    }
}
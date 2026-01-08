using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections.Generic;
using Dan.Main;   // เรียกใช้ Asset Leaderboard
using Dan.Models; // เรียกใช้รูปแบบข้อมูล Entry

public class LeaderboardUI : MonoBehaviour
{
    // *** เอา Public Key ยาวๆ ของคุณมาใส่ตรงนี้ ***
    private const string PublicKey = "afa493b03a2ac4179f3800a51f221094dad61f15e2be5da96de2060c7bee6d3e";

    [Header("UI Components")]
    public Transform entryContainer;    // พื้นที่ที่จะเอาชื่อไปวาง (Content ใน ScrollView)
    public GameObject entryTemplate;    // Prefab แถบชื่อ+คะแนน
    public TextMeshProUGUI TextScore;   // แสดงคะแนนผู้เล่นปัจจุบัน

    [Header("Input (Game Over Screen)")]
    public TMP_InputField nameInput;    // ช่องกรอกชื่อ
    public GameObject inputArea;        // กล่องรวมช่องกรอกชื่อ

    private int currentScore = 0;

    void Start()
    {
        // ดึงคะแนนจาก GameManager (ถ้ามี)
        if (GameManager.Instance != null)
        {
            currentScore = GameManager.Instance.GetScore();
        }
        
        if (TextScore != null)
            TextScore.text = "Your Score: " + currentScore.ToString();

        // โหลดข้อมูล Leaderboard ทันทีที่เริ่ม
        RefreshLeaderboard();
    }

    // ปุ่มกด "ส่งคะแนน"
    public void SubmitScore()
    {
        // 1. เช็คว่าชื่อว่างไหม
        if (string.IsNullOrEmpty(nameInput.text)) return;

        // 2. ส่งคะแนนไปที่ Server
        Debug.Log($"Sending Score: {nameInput.text} : {currentScore}");
        
        LeaderboardCreator.UploadNewEntry(PublicKey, nameInput.text, currentScore, (msg) => {
            
            // 3. เมื่อส่งเสร็จ ให้ซ่อนช่องกรอกชื่อ
            if (inputArea != null)
                inputArea.SetActive(false);

            // 4. โหลดตารางคะแนนใหม่ทันทีเพื่อแสดงชื่อเรา
            RefreshLeaderboard();
        });
    }

    // ฟังก์ชันโหลดคะแนน (ใช้ผูกกับปุ่ม Refresh ได้)
    public void RefreshLeaderboard()
    {
        LeaderboardCreator.GetLeaderboard(PublicKey, (entries) => {
            UpdateUI(entries);
        });
    }

    // ฟังก์ชันอัปเดตหน้าจอ (แก้ไขจาก Highscore เป็น Entry[])
    void UpdateUI(Entry[] entries)
    {
        // 1. ลบรายการเก่าทิ้งก่อน (ยกเว้น Template)
        foreach (Transform child in entryContainer)
        {
            if (child.gameObject != entryTemplate) Destroy(child.gameObject);
        }

        // 2. ปิด Template ต้นฉบับไว้
        entryTemplate.SetActive(false);

        // 3. วนลูปสร้างรายการใหม่ (โชว์สูงสุด 10 อันดับแรก)
        int loopLength = (entries.Length < 10) ? entries.Length : 10;

        for (int i = 0; i < loopLength; i++)
        {
            GameObject entry = Instantiate(entryTemplate, entryContainer);
            entry.SetActive(true);
            
            // ค้นหา Text ใน Prefab แล้วใส่ค่า
            TextMeshProUGUI[] texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
            
            // สมมติว่าใน Prefab: อันตัวแรกคือลำดับ/ชื่อ, อันตัวที่สองคือคะแนน
            if (texts.Length >= 2)
            {
                // msg[i].Username คือชื่อ, msg[i].Score คือคะแนน
                texts[0].text = (i + 1) + ". " + entries[i].Username; 
                texts[1].text = entries[i].Score.ToString("N0");      
            }
            // กรณีมี Text เดียว (ชื่อรวมคะแนน) หรือรูปแบบอื่น ให้แก้ตรงนี้ครับ
            else if (texts.Length == 1) 
            {
                texts[0].text = $"{i + 1}. {entries[i].Username} - {entries[i].Score}";
            }
        }
    }
}
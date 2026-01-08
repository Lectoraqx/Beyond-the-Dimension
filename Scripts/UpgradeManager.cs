using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("UI Reference")]
    public GameObject upgradePanel; 
    public PlayerMovement player;   

    [Header("Card Objects (ลากการ์ดมาใส่ให้ครบ)")]
    public GameObject speedCard; 
    public GameObject sizeCard;  
    public GameObject countCard; 
    public GameObject critCard;
    public GameObject armorCard;
    public GameObject dashCard;
    public GameObject skinCard;

    [Header("Buttons (ลากปุ่มในการ์ดมาใส่)")]
    public Button speedBtn;
    public Button sizeBtn;
    public Button countBtn;
    public Button critBtn;
    public Button armorBtn;
    public Button dashBtn;
    public Button skinBtn;

    [Header("Settings")]
    public float cardSpacing = 550f; 

    void Awake()
    {
        Instance = this;
        if(upgradePanel != null) upgradePanel.SetActive(false); 
    }

    void Start()
    {
        // กันเหนียว: ถ้าลืมลาก Player มาใส่ ให้หาเอง
        if (player == null)
        {
            player = FindObjectOfType<PlayerMovement>();
        }

        // ผูกปุ่มกด
        BindButton(speedBtn, "Speed");
        BindButton(sizeBtn, "Size");
        BindButton(countBtn, "Count");
        BindButton(critBtn, "Crit");
        BindButton(armorBtn, "Armor");
        BindButton(dashBtn, "DashCool");
        BindButton(skinBtn, "Skin");
    }

    // ฟังก์ชันช่วยผูกปุ่ม (ลดโค้ดซ้ำ)
    void BindButton(Button btn, string type)
    {
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners(); // ล้างของเก่าก่อนกันเบิ้ล
            btn.onClick.AddListener(() => ApplyUpgrade(type));
        }
    }

    public void ShowUpgradeUI()
    {
        if (player == null) return;

        // 1. ปิดการ์ดทุกใบก่อน (Reset)
        DisableAllCards();

        // 2. รวบรวมการ์ดที่ "ยังอัปเกรดได้" (ยังไม่ตัน) ใส่ตะกร้า
        List<GameObject> availableCards = new List<GameObject>();

        if (speedCard && player.speedLevel < 5) availableCards.Add(speedCard);
        if (sizeCard && player.sizeLevel < 5) availableCards.Add(sizeCard);
        if (countCard && player.countLevel < 5) availableCards.Add(countCard);
        
        if (critCard && player.critLevel < 5) availableCards.Add(critCard);
        if (armorCard && player.armorLevel < 5) availableCards.Add(armorCard);
        if (dashCard && player.dashCoolLevel < 5) availableCards.Add(dashCard);
        
        // Skin เช็คว่ามีให้เปลี่ยนไหม
        if (skinCard && player.bulletPrefabs != null && player.bulletPrefabs.Length > 1) 
            availableCards.Add(skinCard);

        // *** จุดที่แก้ไข: ถ้าไม่มีอะไรให้อัปแล้ว ไม่ต้องหยุดเกม ***
        if (availableCards.Count == 0)
        {
            Debug.Log("Max Level Reached! No upgrades available.");
            return; // ออกจากฟังก์ชันเลย เกมไม่หยุด
        }

        // ถ้ามีการ์ด -> หยุดเกม แล้วโชว์
        upgradePanel.SetActive(true);
        Time.timeScale = 0f; 

        // 3. สุ่มหยิบมา 3 ใบ (หรือเท่าที่มี)
        int pickCount = Mathf.Min(3, availableCards.Count);
        
        for (int i = 0; i < pickCount; i++)
        {
            int randomIndex = Random.Range(0, availableCards.Count);
            availableCards[randomIndex].SetActive(true); // เปิดการ์ด
            availableCards.RemoveAt(randomIndex);        // เอาออกจากกองสุ่ม
        }

        // 4. จัดตำแหน่ง
        RepositionCards();
    }

    void DisableAllCards()
    {
        if(speedCard) speedCard.SetActive(false);
        if(sizeCard) sizeCard.SetActive(false);
        if(countCard) countCard.SetActive(false);
        if(critCard) critCard.SetActive(false);
        if(armorCard) armorCard.SetActive(false);
        if(dashCard) dashCard.SetActive(false);
        if(skinCard) skinCard.SetActive(false);
    }

    void RepositionCards()
    {
        List<GameObject> activeCards = new List<GameObject>();

        // เช็คเรียงลำดับ (เพื่อให้การ์ดเรียงสวยงามเสมอ Speed -> Size -> ...)
        if (speedCard && speedCard.activeSelf) activeCards.Add(speedCard);
        if (sizeCard && sizeCard.activeSelf) activeCards.Add(sizeCard);
        if (countCard && countCard.activeSelf) activeCards.Add(countCard);
        if (critCard && critCard.activeSelf) activeCards.Add(critCard);
        if (armorCard && armorCard.activeSelf) activeCards.Add(armorCard);
        if (dashCard && dashCard.activeSelf) activeCards.Add(dashCard);
        if (skinCard && skinCard.activeSelf) activeCards.Add(skinCard);

        int count = activeCards.Count;
        if (count == 0) return;

        // คำนวณจุดเริ่มต้น X เพื่อให้กึ่งกลาง
        float startX = -((count - 1) * cardSpacing) / 2f;

        for (int i = 0; i < count; i++)
        {
            GameObject card = activeCards[i];
            RectTransform rect = card.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = new Vector2(startX + (i * cardSpacing), 0f);
            }
        }
    }

    public void ApplyUpgrade(string type)
    {
        if (player != null)
        {
            player.UpgradeStat(type);
        }
        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
using UnityEngine;
using UnityEngine.UI; // [ใหม่] เพิ่มบรรทัดนี้เพื่อใช้ Button
using TMPro; 
using Dan.Main; 
using System.Collections.Generic;

public class LeaderboardManager : MonoBehaviour
{
    // Key ของคุณ
    private const string PublicKey = "afa493b03a2ac4179f3800a51f221094dad61f15e2be5da96de2060c7bee6d3e";

    [Header("UI References")]
    [SerializeField] private Transform nameContainer;   
    [SerializeField] private Transform scoreContainer;  
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private Button refreshButton; // [ใหม่] ลากปุ่ม Refresh มาใส่ตรงนี้

    // ตัวแปรเก็บรายการ Text
    private List<TextMeshProUGUI> nameTexts = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> scoreTexts = new List<TextMeshProUGUI>();

    private int currentScore = 0;
    private bool isInitialized = false; 

    private void Start()
    {
        InitializeLists();
        isInitialized = true; 
        
        // ผูกฟังก์ชันปุ่มผ่านโค้ด (หรือจะไปลากใน Inspector ก็ได้)
        if (refreshButton != null)
        {
            refreshButton.onClick.AddListener(OnRefreshClicked);
        }

        UpdateLeaderboardData();
    }

    private void OnEnable()
    {
        if (!isInitialized) return;
        UpdateLeaderboardData();
    }

    // [ใหม่] ฟังก์ชันสำหรับปุ่มกด Refresh
    public void OnRefreshClicked()
    {
        // ปิดปุ่มชั่วคราวกันคนกดย้ำๆ จน API พัง
        if (refreshButton != null) refreshButton.interactable = false;
        
        Debug.Log("Refeshing Leaderboard...");
        UpdateLeaderboardData();
    }

    void UpdateLeaderboardData()
    {
        if (GameManager.Instance != null)
        {
            currentScore = GameManager.Instance.GetScore();
            // Debug.Log("Leaderboard Got Score: " + currentScore);
        }

        GetLeaderboard();
    }

    void InitializeLists()
    {
        nameTexts.Clear();
        scoreTexts.Clear();

        if (nameContainer != null)
        {
            foreach (Transform child in nameContainer)
            {
                TextMeshProUGUI txt = child.GetComponent<TextMeshProUGUI>();
                if (txt != null) nameTexts.Add(txt);
            }
        }

        if (scoreContainer != null)
        {
            foreach (Transform child in scoreContainer)
            {
                TextMeshProUGUI txt = child.GetComponent<TextMeshProUGUI>();
                if (txt != null) scoreTexts.Add(txt);
            }
        }
    }

    public void GetLeaderboard()
    {
        if (nameTexts.Count == 0) InitializeLists();

        LeaderboardCreator.GetLeaderboard(PublicKey, ((msg) => {
            int loopLength = (msg.Length < nameTexts.Count) ? msg.Length : nameTexts.Count;
            
            for (int i = 0; i < loopLength; i++)
            {
                nameTexts[i].text = msg[i].Username;
                scoreTexts[i].text = msg[i].Score.ToString("N0");
            }
            
            for (int i = loopLength; i < nameTexts.Count; i++)
            {
                nameTexts[i].text = "-";
                scoreTexts[i].text = "0";
            }

            // [ใหม่] เมื่อโหลดเสร็จแล้ว ให้เปิดปุ่มให้กดได้อีกครั้ง
            if (refreshButton != null) refreshButton.interactable = true;
        }));
    }

    public void SubmitScore()
    {
        if (usernameInput == null || string.IsNullOrEmpty(usernameInput.text)) return;
        
        // ปิดปุ่มตอนส่งคะแนนด้วยก็ได้เพื่อความเนียน
        if (refreshButton != null) refreshButton.interactable = false;

        Debug.Log($"Submitting: {usernameInput.text} Score: {currentScore}");

        LeaderboardCreator.UploadNewEntry(PublicKey, usernameInput.text, currentScore, ((msg) => {
            GetLeaderboard(); // เรียก GetLeaderboard ซึ่งจะไปเปิดปุ่มคืนตอนจบเอง
            usernameInput.text = "";
        }));
    }
}
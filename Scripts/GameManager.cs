using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; 
    
    [Header("In-Game UI")]
    public TextMeshProUGUI scoreText; // คะแนนมุมจอตอนเล่น
    public GameObject hudPanel;       // หลอดเลือด/Dash

    [Header("Game Over UI")]
    public GameObject endGameScreen;       // หน้าจอจบเกมรวม (Parent)
    public TextMeshProUGUI finalScoreText; // ข้อความ Score ฝั่งซ้าย
    public TextMeshProUGUI highScoreText;  // ข้อความ High Score ฝั่งซ้าย

    [Header("Game Settings")]
    [SerializeField] private int score = 0; 
    
    // รายการคะแนนสำหรับอัปเกรด
    public int[] upgradeMilestones = { 
        500, 1000, 2000, 4000, 8000, 
        12000, 20000, 40000, 60000, 80000, 
        100000, 150000, 200000, 250000 
    };
    private int currentMilestoneIndex = 0;

    private void Awake()
    {
        // 1. Singleton Pattern
        if (Instance == null) 
        {
            Instance = this;
        }
        else 
        {
            Destroy(gameObject); 
            return; 
        }
        
        // เริ่มเกม: ปิดหน้าจบเกม, เปิด HUD
        if (endGameScreen != null) endGameScreen.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        // *** แก้ไข 1: สั่งเปิดคะแนนมุมจอกลับมาตอนเริ่มเกมใหม่ ***
        if (scoreText != null) scoreText.gameObject.SetActive(true);
        
        UpdateScoreDisplay(); 
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreDisplay();
        CheckForUpgrade();
    }

    public int GetScore()
    {
        return score;
    }

    void CheckForUpgrade()
    {
        if (currentMilestoneIndex < upgradeMilestones.Length && score >= upgradeMilestones[currentMilestoneIndex])
        {
            if (UpgradeManager.Instance != null) 
                UpgradeManager.Instance.ShowUpgradeUI();
                
            currentMilestoneIndex++;
        }
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null) scoreText.text = "Score: " + score.ToString("N0");
    }
    
    // ==========================================
    // ส่วนที่ทำงานตอนจบเกม (Game Over)
    // ==========================================
    public void GameOver()
    {
        Time.timeScale = 0f; 

        // 2. ปิด HUD (หลอดเลือด/Dash)
        if (hudPanel != null) hudPanel.SetActive(false);

        // *** แก้ไข 2: สั่งซ่อนคะแนนมุมซ้ายบน เพื่อไม่ให้ทับหน้าจบเกม ***
        if (scoreText != null) scoreText.gameObject.SetActive(false);

        // 3. จัดการ Local High Score
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > currentHighScore)
        {
            currentHighScore = score;
            PlayerPrefs.SetInt("HighScore", currentHighScore);
            PlayerPrefs.Save(); 
        }

        // 4. อัปเดตข้อความบนหน้า Game Over
        if (finalScoreText != null) finalScoreText.text = "SCORE : " + score.ToString("N0");
        if (highScoreText != null) highScoreText.text = "HIGH SCORE : " + currentHighScore.ToString("N0");

        // 5. เปิดหน้าจบเกม
        if (endGameScreen != null) endGameScreen.SetActive(true); 
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); 
    }
}
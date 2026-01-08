using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // สำหรับ Slider

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI; // ลากตัว PauseMenu ที่เราสร้างไว้มาใส่
    public Slider volumeSlider;    // ลาก Slider มาใส่

    public static bool isPaused = false; // เช็คว่าหยุดอยู่ไหม

    void Start()
    {
        // เริ่มเกมมา ปิดหน้า Pause ก่อนเสมอ
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);

        // ตั้งค่า Slider ให้ตรงกับเสียงปัจจุบัน
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            // สั่งให้ Slider ทำงานเมื่อมีการเลื่อน
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    void Update()
    {
        // กด ESC เพื่อหยุด หรือ เล่นต่อ
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // ฟังก์ชันเล่นต่อ (Resume)
    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // เวลาเดินปกติ
        isPaused = false;
    }

    // ฟังก์ชันหยุดเกม (Pause)
    void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // หยุดเวลา (โลกหยุดหมุน)
        isPaused = true;
    }

    // ฟังก์ชันปรับเสียง (เชื่อมกับ Slider)
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume; // ปรับความดังรวมของเกม (0 ถึง 1)
    }

    // ฟังก์ชันกลับหน้า Main Menu
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // **สำคัญมาก** ต้องคืนค่าเวลาก่อนเปลี่ยนฉาก ไม่งั้นฉากหน้าจะค้าง
        isPaused = false;
        SceneManager.LoadScene("MainMenu"); // ใส่ชื่อฉาก Main Menu ของคุณให้ถูกต้อง
    }

    // ฟังก์ชันออกจากเกม (แถมให้)
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
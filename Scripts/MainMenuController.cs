using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // โหลดฉากเล่นเกม
    public void PlayGame()
    {
        // "GameScene" คือชื่อฉากเกมของคุณ (ต้องตรงเป๊ะๆ)
        SceneManager.LoadScene("GameScene"); 
    }

    // ออกจากเกม
    public void QuitGame()
    {
        Debug.Log("ออกจากเกมแล้ว");
        Application.Quit();
    }
}
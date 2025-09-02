using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public Canvas mainHUD; // 🎯 کانواس اصلی که HUD بازی رو نشون میده (جون، امتیاز و ...)

    public int baseLives = 5;
    private int currentHits = 0;

    public GameObject gameOverPanel;
    public GameObject ball;

    public int currentScore = 0;
    private int totalLives;

    void Start()
    {
        totalLives = baseLives + GameData.extraHearts;
        GameData.extraHearts = 0;

        currentScore = GameData.lastScore;
        GameData.lastScore = 0;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            currentHits++;
            if (currentHits >= totalLives)
            {
                ShowGameOver();
            }
        }
    }

    void ShowGameOver()
    {
        if (ball != null)
            ball.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f; 
    }

    public void GoToShop()
    {
        GameData.lastLevel = SceneManager.GetActiveScene().name;
        GameData.lastScore = currentScore;
        GameData.extraHearts = 0;

        Time.timeScale = 1f;  
        SceneManager.LoadScene("shop");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        GameData.lastScore = 0;
        GameData.extraHearts = 0;

        // 🔹 غیر فعال کردن HUD قبل از ری‌استارت
        if (mainHUD != null)
            mainHUD.gameObject.SetActive(false);

        // 🔹 غیر فعال کردن پنل گیم‌اوور
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // فعال کردن توپ در صورت نیاز
        if (ball != null)
            ball.SetActive(true);

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

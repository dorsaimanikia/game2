using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    private bool isPaused = false;

    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "Shop" || currentScene == "MainMenu")
        {
            Destroy(gameObject);
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Destroy(gameObject);

        GameObject canvas = GameObject.Find("GameCanvas");
        if (canvas != null)
            Destroy(canvas);

        SceneManager.LoadScene("MainMenu");
    }

    public void GoToShop()
    {
        Time.timeScale = 1f;

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        PlayerPrefs.SetInt("LastLevelIndex", currentSceneIndex);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Destroy(gameObject);

        SceneManager.LoadScene("Shop");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        GameData.lastScore = 0;
        GameData.lastLevel = "level1";

        if (pausePanel != null)
            pausePanel.SetActive(false);

        SceneManager.LoadScene("level1");
    }
}

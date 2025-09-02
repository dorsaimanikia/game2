using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ScoreOnDrag : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public GameObject levelCanvas;
    public GameObject wincanvas;

    private ScoreModifier scoreModifier;
    private bool hasAdvanced = false;
    private Camera cam;
    private bool isDragging = false;
    private Vector3 previousMousePos;
    private Rigidbody2D rb;

    private int cheatClickCount = 0;
    private float lastClickTime = 0f;
    private float cheatMaxInterval = 1f;

    void Start()
    {
        Time.timeScale = 1f;

        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();

        score = GameData.lastScore;

        string currentScene = SceneManager.GetActiveScene().name;

        // 🔹 مقدار شروع هر مرحله بر اساس مرحله فعلی
        if (currentScene == "level1" && score < 0)
            score = 0;
        else if (currentScene == "level2" && score < 20)
            score = 20;
        else if (currentScene == "level3" && score < 40)
            score = 40;
        else if (currentScene == "level4" && score < 60)
            score = 60;
        else if (currentScene == "level5" && score < 70)
            score = 70;
        else if (currentScene == "level6" && score < 80)
            score = 80;

        UpdateScoreUI();

        scoreModifier = FindObjectOfType<ScoreModifier>();

        if (levelCanvas != null) levelCanvas.SetActive(true);
        if (wincanvas != null) wincanvas.SetActive(false);

        Debug.Log("✅ امتیاز شروع مرحله: " + score);
    }

    void Update()
    {
        HandleDragging();
        HandleCheatClick();
    }

    void HandleDragging()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging)
        {
            AddScore();
            previousMousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            previousMousePos.z = 0f;
            isDragging = true;

            if (rb != null)
                rb.isKinematic = true;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 currentMousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            currentMousePos.z = 0f;

            Vector3 dragDirection = currentMousePos - previousMousePos;
            Vector3 reverseDirection = -dragDirection;

            float moveStrength = 10f;

            // ✨ فقط حرکت به سمت بالا یا افقی مجاز است — به پایین نمی‌آید
            if (dragDirection.y < 0f)
                reverseDirection.y = 0f; // حذف حرکت رو به پایین
            else if (dragDirection.y > 0.01f)
                moveStrength *= 1.5f; // تقویت حرکت به سمت بالا

            transform.position += reverseDirection * moveStrength * Time.deltaTime;

            previousMousePos = currentMousePos;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            if (rb != null)
                rb.isKinematic = false;
        }
    }

    void HandleCheatClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;
            bool isInTopRight = mousePos.x > Screen.width * 0.85f && mousePos.y > Screen.height * 0.85f;

            if (!isInTopRight)
            {
                cheatClickCount = 0;
                return;
            }

            float currentTime = Time.time;
            if (currentTime - lastClickTime > cheatMaxInterval)
                cheatClickCount = 0;

            cheatClickCount++;
            lastClickTime = currentTime;

            if (cheatClickCount >= 3 && !hasAdvanced)
            {
                Debug.Log("🎯 چیت‌کد فعال شد");
                hasAdvanced = true;
                if (levelCanvas != null)
                    levelCanvas.SetActive(false);
                SaveGameData();
                StartCoroutine(LoadNextSceneByScore());
            }
        }
    }

    void AddScore()
    {
        if (hasAdvanced) return;

        int amount = (scoreModifier != null && scoreModifier.isDoubleScore) ? 2 : 1;
        score += amount;

        GameData.lastScore = score;
        UpdateScoreUI();

        if (!hasAdvanced)
        {
            if (score >= 90 && SceneManager.GetActiveScene().name == "level6")
            {
                hasAdvanced = true;
                SaveGameData();
                if (levelCanvas != null) levelCanvas.SetActive(false);
                if (wincanvas != null)
                {
                    wincanvas.SetActive(true);
                    Time.timeScale = 0f;
                    Debug.Log("🎉 تبریک! بازی تموم شد → نمایش WinCanvas");
                }
            }
            else
            {
                SaveGameData();
                StartCoroutine(LoadNextSceneByScore());
            }
        }
    }

    IEnumerator LoadNextSceneByScore()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (score >= 20 && currentScene == "level1")
        {
            yield return LoadNext("level2");
        }
        else if (score >= 40 && currentScene == "level2")
        {
            yield return LoadNext("level3");
        }
        else if (score >= 60 && currentScene == "level3")
        {
            yield return LoadNext("level4");
        }
        else if (score >= 70 && currentScene == "level4")
        {
            yield return LoadNext("level5");
        }
        else if (score >= 80 && currentScene == "level5")
        {
            yield return LoadNext("level6");
        }
    }

    IEnumerator LoadNext(string sceneName)
    {
        hasAdvanced = true;
        if (levelCanvas != null) levelCanvas.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(sceneName);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void SaveGameData()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        GameData.lastLevel = currentScene;
        GameData.lastScore = score;
    }
}

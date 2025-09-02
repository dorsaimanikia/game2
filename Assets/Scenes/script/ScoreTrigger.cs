using UnityEngine;
using TMPro;

public class ScoreTriggerSimple : MonoBehaviour
{
    public int score = 0;
    public int scoreToAdvance = 20;
    public TextMeshProUGUI scoreText;
    public GameObject wincanvas;

    void Start()
    {
        UpdateScoreUI();
        if (wincanvas != null)
            wincanvas.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (score >= scoreToAdvance && wincanvas != null)
        {
            wincanvas.SetActive(true);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}

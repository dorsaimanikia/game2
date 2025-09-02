using UnityEngine;

public class ScoreModifier : MonoBehaviour
{
    [Header("Double Score Settings")]
    public float doubleScoreDuration = 5f;

    private bool isDoubleScoreActive = false;
    private float doubleScoreEndTime;

    public bool isDoubleScore
    {
        get { return isDoubleScoreActive && Time.time <= doubleScoreEndTime; }
    }

    public void ActivateDoubleScore()
    {
        ActivateDoubleScore(doubleScoreDuration);
    }

    public void ActivateDoubleScore(float duration)
    {
        isDoubleScoreActive = true;
        doubleScoreEndTime = Time.time + duration;
        Debug.Log("2d score: " + duration + " seccond");
    }

    void Update()
    {
        if (isDoubleScoreActive && Time.time > doubleScoreEndTime)
        {
            isDoubleScoreActive = false;
            Debug.Log("done");
        }
    }
}

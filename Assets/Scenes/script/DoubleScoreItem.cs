using UnityEngine;

public class DoubleScoreItem : MonoBehaviour
{
    public float duration = 10f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreModifier modifier = FindObjectOfType<ScoreModifier>();
            if (modifier != null)
            {
                modifier.ActivateDoubleScore(duration);
                Debug.Log("2d item");
            }

            Destroy(gameObject);
        }
    }
}

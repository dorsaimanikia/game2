using UnityEngine;
using UnityEngine.UI;

public class BallLivesVisual : MonoBehaviour
{
    [Header("Lives Settings")]
    public int totalLives = 5;
    public Image heart1;
    public Image heart2;
    public Image heart3;
    public Image heart4;
    public Image heart5;

    private int currentLives;
    private Vector3 startPosition;
    private Image[] heartIcons;

    void Start()
    {
        currentLives = totalLives;
        startPosition = transform.position;

        heartIcons = new Image[] { heart1, heart2, heart3, heart4, heart5 };

        foreach (Image heart in heartIcons)
        {
            heart.enabled = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            currentLives--;

            if (currentLives >= 0 && currentLives < heartIcons.Length)
            {
                heartIcons[currentLives].enabled = false;
            }

            if (currentLives <= 0)
            {
                Debug.Log("Game Over!");

                transform.position = startPosition;
                GetComponent<Rigidbody2D>().velocity = Vector2.zero;

                currentLives = totalLives;

                foreach (Image heart in heartIcons)
                {
                    heart.enabled = true;
                }
            }
            else
            {
                Debug.Log("left heart:" + currentLives);
            }
        }
    }
}

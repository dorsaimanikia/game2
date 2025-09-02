using UnityEngine;

public class PlayerSpriteLoader : MonoBehaviour
{
    [Header("Ball Sprites")]
    public Sprite footballSprite;
    public Sprite basketballSprite;
    public Sprite tenisBallSprite;
    public Sprite defaultSprite;

    [Header("Ball Renderer")]
    public SpriteRenderer targetRenderer;

    private void Start()
    {
        if (targetRenderer == null)
        {
            //Debug.LogError("targetRenderer is not assigned in PlayerSpriteLoader");
            return;
        }

        string selectedBall = PlayerPrefs.GetString("BALL", "FOOTBALL");

        switch (selectedBall)
        {
            case "FOOTBALL":
                targetRenderer.sprite = footballSprite;
                break;
            case "BASKETBALL":
                targetRenderer.sprite = basketballSprite;
                break;
            case "TENISBALL":
                targetRenderer.sprite = tenisBallSprite;
                break;
            default:
                targetRenderer.sprite = defaultSprite;
                break;
        }
    }
}
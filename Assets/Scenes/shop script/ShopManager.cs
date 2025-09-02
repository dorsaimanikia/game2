using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("Shop loaded. Waiting for user selection...");
    }

    public void ApplyPurchasedItemsAndReturn()
    {
        string hearts = PlayerPrefs.GetString("HEARTS", "HEART1");

        switch (hearts)
        {
            case "HEART1":
                GameData.extraHearts = 1;
                break;
            case "HEART2":
                GameData.extraHearts = 2;
                break;
            case "HEART3":
                GameData.extraHearts = 3;
                break;
            default:
                GameData.extraHearts = 1;
                break;
        }

        string ball = PlayerPrefs.GetString("BALL", "FOOTBALL");
        Debug.Log($"Applied items: Hearts = {GameData.extraHearts}, Ball = {ball}");

        ReturnToLastLevel();
    }

    private void ReturnToLastLevel()
    {
        int lastLevelIndex = PlayerPrefs.GetInt("LastLevelIndex", 0);
        SceneManager.LoadScene(lastLevelIndex);
    }
}

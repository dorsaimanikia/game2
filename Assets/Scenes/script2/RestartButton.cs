using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    public void RestartGame()
    {
        // پاک کردن اطلاعات ذخیره‌شده (اختیاری)
        GameData.lastScore = 0;
        GameData.lastLevel = "level1";

        // بارگذاری لول اول
        SceneManager.LoadScene("level1");
    }
}

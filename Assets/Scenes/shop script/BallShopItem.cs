using UnityEngine;
using UnityEngine.SceneManagement;

public class BallShopItem : MonoBehaviour
{
    public string levelToLoad; // اسم مرحله مقصد

    public void OnClickBuy()
    {
        // اگر شاپ تایم‌اسکیل رو صفر کرده باشه، برگردون به حالت نرمال
        Time.timeScale = 1f;

        // لود مرحله مقصد
        SceneManager.LoadScene(levelToLoad);
    }
}

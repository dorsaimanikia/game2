using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class CheatManager : MonoBehaviour
{
    private int tapCount = 0;
    private float lastTapTime = 0f;
    private float maxInterval = 1f; // فاصله‌ی مجاز بین لمس‌ها

    void Update()
    {
        if (Time.timeScale == 0f) return;

        bool tapped = false;
        Vector2 tapPosition = Vector2.zero;

        // Mouse
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
            {
                tapped = true;
                tapPosition = Input.mousePosition;
            }
        }

        // Touch
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                tapped = true;
                tapPosition = Input.GetTouch(0).position;
            }
        }

        if (tapped)
        {
            bool isInTopRight = tapPosition.x > Screen.width * 0.85f && tapPosition.y > Screen.height * 0.85f;
            if (!isInTopRight)
            {
                tapCount = 0;
                return;
            }

            float currentTime = Time.time;

            if (currentTime - lastTapTime > maxInterval)
            {
                tapCount = 0;
            }

            tapCount++;
            lastTapTime = currentTime;

            Debug.Log("👆 Tap Count: " + tapCount);

            if (tapCount >= 4)
            {
                tapCount = 0;
                LoadLevel2();
            }
        }
    }

    void LoadLevel2()
    {
        Debug.Log("🚀 چیت‌کد فعال شد! رفتن به level2");
        SceneManager.LoadScene("level2"); // مطمئن شو اسم دقیق Scene همین باشه
    }
}

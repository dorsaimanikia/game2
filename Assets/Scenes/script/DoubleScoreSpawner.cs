using UnityEngine;

public class DoubleScoreSpawner : MonoBehaviour
{
    public GameObject doubleScorePrefab;
    public float spawnInterval = 4f;

    private Camera cam;
    private Vector2 spawnAreaMin;
    private Vector2 spawnAreaMax;

    void Start()
    {
        cam = Camera.main;

        // محاسبه‌ی محدوده‌ی قابل‌دید بر اساس دوربین
        Vector2 bottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector2 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.nearClipPlane));

        spawnAreaMin = bottomLeft;
        spawnAreaMax = topRight;

        InvokeRepeating("SpawnNewItem", spawnInterval, spawnInterval);
    }

    void SpawnNewItem()
    {
        Vector2 randomPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        GameObject spawnedItem = Instantiate(doubleScorePrefab, randomPos, Quaternion.identity);
        Destroy(spawnedItem, 3f);
    }
}

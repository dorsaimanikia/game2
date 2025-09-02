using UnityEngine;

public class SpeedItemSpawner : MonoBehaviour
{
    public GameObject speedItemPrefab;
    public float spawnInterval = 4f;
    public float itemLifetime = 3f;

    private Vector2 spawnAreaMin;
    private Vector2 spawnAreaMax;

    void Start()
    {
        // گرفتن محدوده‌ی قابل‌دید از دوربین
        Camera cam = Camera.main;

        Vector2 bottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector2 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.nearClipPlane));

        spawnAreaMin = bottomLeft;
        spawnAreaMax = topRight;

        InvokeRepeating("SpawnSpeedItem", 0f, spawnInterval);
    }

    void SpawnSpeedItem()
    {
        Vector2 randomPosition = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        GameObject item = Instantiate(speedItemPrefab, randomPosition, Quaternion.identity);
        Destroy(item, itemLifetime);
    }
}

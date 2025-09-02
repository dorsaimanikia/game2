using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public Transform spawnPoint;

    public GameObject redBallPrefab;
    public GameObject blueBallPrefab;
    public GameObject greenBallPrefab;

    void Start()
    {
        string selected = PlayerPrefs.GetString("BALL");

        GameObject selectedPrefab = redBallPrefab;

        if (selected == "BlueBall") selectedPrefab = blueBallPrefab;
        else if (selected == "GreenBall") selectedPrefab = greenBallPrefab;

        Instantiate(selectedPrefab, spawnPoint.position, Quaternion.identity);
            Debug.Log("BallSpawner اجرا شد");
    }
}

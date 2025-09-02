using UnityEngine;

public class SpeedItem : MonoBehaviour
{
    public float boostDuration = 10f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<SpeedBooster>()?.ActivateBoost(boostDuration);
            Destroy(gameObject);
        }
    }
}

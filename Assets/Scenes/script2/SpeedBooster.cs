using UnityEngine;

public class SpeedBooster : MonoBehaviour
{
    public float normalSpeed = 5f;
    public float boostedSpeed = 40f;
    private Rigidbody2D rb;
    private bool isBoosted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ActivateBoost(float duration)
    {
        if (!isBoosted)
        {
            isBoosted = true;
            rb.velocity *= boostedSpeed / normalSpeed;
            Invoke("DeactivateBoost", duration);
        }
    }

    void DeactivateBoost()
    {
        rb.velocity *= normalSpeed / boostedSpeed;
        isBoosted = false;
    }
}

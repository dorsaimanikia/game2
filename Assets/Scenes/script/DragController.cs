using UnityEngine;

public class DragController : MonoBehaviour
{
    public LineRenderer line;
    public Rigidbody2D rb;
    public float dragLimit = 2f;
    public float maxSpeed = 5f;
    public AudioClip dragSound;

    private Camera cam;
    private bool isDragging;
    private AudioSource audioSource;

    Vector3 MousePosition {
        get {
            Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0f;
            return pos;
        }
    }

    private void Start()
    {
        cam = Camera.main;
        line.positionCount = 2;
        line.SetPosition(0, Vector2.zero);
        line.SetPosition(1, Vector2.zero);
        line.enabled = false;

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging)
            DragStart();

        if (isDragging)
            Drag();

        if (Input.GetMouseButtonUp(0) && isDragging)
            DragEnd();
    }

    void DragStart()
    {
        isDragging = true;
        line.enabled = true;
        line.SetPosition(0, MousePosition);

        if (audioSource != null && dragSound != null)
            audioSource.PlayOneShot(dragSound);
    }

    void Drag()
    {
        Vector3 startPos = line.GetPosition(0);
        Vector3 currentPos = MousePosition;
        Vector3 distance = currentPos - startPos;

        if (distance.magnitude <= dragLimit)
            line.SetPosition(1, currentPos);
        else
            line.SetPosition(1, startPos + distance.normalized * dragLimit);
    }

    void DragEnd()
    {
        isDragging = false;
        line.enabled = false;

        Vector3 startPos = line.GetPosition(0);
        Vector3 endPos = line.GetPosition(1);
        Vector3 dragVector = endPos - startPos;

        Vector3 velocityToApply = -dragVector.normalized * Mathf.Min(dragVector.magnitude, dragLimit) * maxSpeed;
        rb.velocity = velocityToApply;
    }
}

using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public AudioClip pickupSound;
    public float rotateSpeed = 60f;
    public float bobHeight = 0.15f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0, Space.World);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 2f) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupSound) AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        if (GameProgress.Instance != null) GameProgress.Instance.Collect();

        Destroy(gameObject);
    }
}
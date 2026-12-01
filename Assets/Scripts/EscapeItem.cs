using UnityEngine;

public class EscapeItem : MonoBehaviour
{
    public GameObject escapePanel;
    public AudioClip sound;
    public float rotateSpeed = 60f;

    void Start()
    {
        if (escapePanel) escapePanel.SetActive(false);
    }

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (sound) AudioSource.PlayClipAtPoint(sound, transform.position);

        var pc = FindFirstObjectByType<PlayerController>();
        if (pc) pc.enabled = false;
        var cam = FindFirstObjectByType<ThirdPersonCamera>();
        if (cam) cam.enabled = false;

        if (escapePanel) escapePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameObject.SetActive(false);
    }
}
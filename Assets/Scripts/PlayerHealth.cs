using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public GameObject gameOverPanel;

    int health;

    void Start()
    {
        health = maxHealth;
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log("Vida: " + health);
        if (health <= 0) Die();
    }

    void Die()
    {
        var pc = GetComponent<PlayerController>();
        if (pc) pc.enabled = false;

        var cam = FindFirstObjectByType<ThirdPersonCamera>();
        if (cam) cam.enabled = false;

        if (gameOverPanel) gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
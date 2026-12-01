using System.Collections;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Destino")]
    public Transform[] destinations;   // Con varios, elige uno al azar
    public float fadeTime = 0.4f;
    public AudioSource sound;

    [Header("Bloqueo")]
    public bool locked = false;
    public AudioSource lockedSound;

    static bool busy;

    public void Unlock() { locked = false; }

    void OnTriggerEnter(Collider other)
    {
        if (busy || !other.CompareTag("Player")) return;

        if (locked)
        {
            if (lockedSound) lockedSound.Play();
            return;
        }

        if (destinations == null || destinations.Length == 0) return;
        StartCoroutine(Teleport(other));
    }

    IEnumerator Teleport(Collider player)
    {
        busy = true;
        if (sound) sound.Play();

        if (ScreenFader.Instance) yield return ScreenFader.Instance.Fade(1f, fadeTime);

        Transform dest = destinations[Random.Range(0, destinations.Length)];
        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.transform.position = dest.position;
        player.transform.rotation = Quaternion.Euler(0, dest.eulerAngles.y, 0);
        cc.enabled = true;

        var cam = FindFirstObjectByType<ThirdPersonCamera>();
        if (cam) cam.SetYaw(dest.eulerAngles.y);

        yield return new WaitForSeconds(0.2f);
        if (ScreenFader.Instance) yield return ScreenFader.Instance.Fade(0f, fadeTime);

        busy = false;
    }

    void OnDrawGizmos()
    {
        if (destinations == null) return;
        Gizmos.color = locked ? Color.red : Color.cyan;
        foreach (var d in destinations)
            if (d) Gizmos.DrawLine(transform.position, d.position);
    }
}
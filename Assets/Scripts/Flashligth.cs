using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    public Light lightSource;
    public float battery = 100f;
    public float drainPerSecond = 1.5f;
    public bool isOn = true;

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame && battery > 0)
            isOn = !isOn;

        if (isOn)
        {
            battery = Mathf.Max(0, battery - drainPerSecond * Time.deltaTime);
            if (battery <= 0) isOn = false;
        }

        // Parpadeo cuando queda poca batería
        bool flicker = isOn && battery < 20f && Random.value < 0.08f;
        lightSource.enabled = isOn && !flicker;
    }

    public void AddBattery(float amount)
    {
        battery = Mathf.Min(100, battery + amount);
    }
}
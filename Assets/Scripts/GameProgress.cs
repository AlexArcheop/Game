using UnityEngine;
using TMPro;

public class GameProgress : MonoBehaviour
{
    public static GameProgress Instance;

    public int required = 3;
    public TMP_Text counterText;
    public Teleporter finalTeleporter;

    int collected;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void Collect()
    {
        collected++;
        UpdateUI();

        if (collected >= required && finalTeleporter != null)
            finalTeleporter.Unlock();
    }

    void UpdateUI()
    {
        if (counterText != null)
            counterText.text = "Fragmentos: " + collected + "/" + required;
    }
}
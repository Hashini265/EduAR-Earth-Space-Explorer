using UnityEngine;
using TMPro;

public class GPSReceiverInfo : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI statusText;

    void OnMouseDown()
    {
        if (infoText != null)
        {
            infoText.text =
                "GPS Receiver\n\n" +
                "A GPS receiver collects signals from multiple satellites.\n\n" +
                "It uses these signals to calculate its location on Earth.";
        }

        if (statusText != null)
        {
            statusText.text = "GPS Status: Signal Received";
        }
    }
}
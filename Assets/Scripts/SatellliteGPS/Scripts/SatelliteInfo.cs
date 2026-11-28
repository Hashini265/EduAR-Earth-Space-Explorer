using UnityEngine;
using TMPro;

public class SatelliteInfo : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    public string satelliteName = "GPS Satellite";

    void OnMouseDown()
    {
        if (infoText != null)
        {
            infoText.text = satelliteName +
                "\n\nThis satellite orbits Earth and transmits GPS signals to receivers on the ground.";
        }
    }
}
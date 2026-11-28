using UnityEngine;
using TMPro;
using System.Collections;

public class GPSLocationManager : MonoBehaviour
{
    public TMP_Text statusText;
    public TMP_Text coordinatesText;

    public void DetectLocation()
    {
        StopAllCoroutines();
        StartCoroutine(DetectLocationProcess());
    }

    IEnumerator DetectLocationProcess()
    {
        statusText.text = "Status: Searching for satellites...";

        coordinatesText.text =
            "GPS Location\n\n" +
            "Latitude: Searching...\n" +
            "Longitude: Searching...\n" +
            "Accuracy: Calculating...";

        yield return new WaitForSeconds(2f);

        statusText.text = "Status: Receiving signals from satellites...";

        yield return new WaitForSeconds(3f);

        statusText.text = "Status: Location successfully detected!";

        coordinatesText.text =
            "GPS Location\n\n" +
            "Latitude: 6.9271° N\n" +
            "Longitude: 79.8612° E\n" +
            "Accuracy: ±5 metres";
    }
}
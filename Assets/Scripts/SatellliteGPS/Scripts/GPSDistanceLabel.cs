using UnityEngine;
using TMPro;

public class GPSDistanceLabel : MonoBehaviour
{
    public Transform satellite;
    public Transform receiver;

    public string satelliteName = "Satellite 1";

    private TextMeshPro text;

    void Start()
    {
        text = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        if (satellite == null || receiver == null || text == null)
            return;

        float distance = Vector3.Distance(
            satellite.position,
            receiver.position
        );

        text.text = satelliteName + "\nDistance: " +
                    distance.ToString("F2") + " units";

        transform.position =
            (satellite.position + receiver.position) / 2f
            + Vector3.up * 0.15f;

        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}
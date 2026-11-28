using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GPSDistanceLine : MonoBehaviour
{
    public Transform satellite;
    public Transform receiver;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();

        line.positionCount = 2;
        line.useWorldSpace = true;

        line.material = new Material(Shader.Find("Sprites/Default"));

        line.startColor = new Color(0.22f, 0.74f, 0.97f);
        line.endColor = new Color(0.22f, 0.74f, 0.97f);

        line.startWidth = 0.015f;
        line.endWidth = 0.015f;
    }

    void Update()
    {
        if (satellite != null && receiver != null)
        {
            line.SetPosition(0, satellite.position);
            line.SetPosition(1, receiver.position);
        }
    }
}
using UnityEngine;

public class GPSSignal : MonoBehaviour
{
    public Transform earth;

    private LineRenderer signalLine;

    void Start()
    {
        signalLine = gameObject.AddComponent<LineRenderer>();

        signalLine.positionCount = 2;
        signalLine.useWorldSpace = true;

        signalLine.startWidth = 0.015f;
        signalLine.endWidth = 0.015f;

        signalLine.material = new Material(
            Shader.Find("Sprites/Default")
        );

        signalLine.startColor = Color.cyan;
        signalLine.endColor = Color.cyan;
    }

    void Update()
    {
        if (earth != null)
        {
            signalLine.SetPosition(0, transform.position);
            signalLine.SetPosition(1, earth.position);
        }
    }
}
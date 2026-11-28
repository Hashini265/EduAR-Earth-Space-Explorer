using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GPSOrbitRing : MonoBehaviour
{
    public float radius = 1.5f;
    public int segments = 120;
    public float lineWidth = 0.012f;

    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.material = new Material(
            Shader.Find("Sprites/Default")
        );

        line.startColor = new Color(0.22f, 0.74f, 0.97f);
        line.endColor = new Color(0.22f, 0.74f, 0.97f);

        for (int i = 0; i < segments; i++)
        {
            float angle = 2 * Mathf.PI * i / segments;

            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );

            line.SetPosition(i, point);
        }
    }
}
using UnityEngine;

// Generates circular warning indicator for  ground slam
[RequireComponent(typeof(LineRenderer))]
public class GroundSlamIndicator : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private int segments = 96;
    [SerializeField] private float lineWidth = 0.15f;

    private void Awake()
    {
        DrawCircle();
    }

    private void OnValidate()
    {
        DrawCircle();
    }

    private void DrawCircle()
    {
        LineRenderer line = GetComponent<LineRenderer>();

        if (line == null)
            return;

        int pointCount = Mathf.Max(3, segments);

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = pointCount;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        // Generate evenly spaced points around the circle
        for (int i = 0; i < pointCount; i++)
        {
            float angle = i * 2f * Mathf.PI / pointCount;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            line.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}
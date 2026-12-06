using UnityEngine;
using UnityEngine.AI;

// Creates navigation obstacles around arena walls
public class MilitaryBossNavMeshBoundary : MonoBehaviour
{
    [SerializeField] private float radius = 25f;
    [SerializeField] private float wallHeight = 10f;
    [SerializeField] private float wallThickness = 2f;
    [SerializeField] private int segments = 16;

    private void Awake()
    {
        CreateBoundary();
    }

    private void CreateBoundary()
    {
        float angleStep = 360f / segments;

        float segmentLength =
            2f * radius * Mathf.Tan(Mathf.PI / segments);

        for (int i = 0; i < segments; i++)
        {
            float angle = i * angleStep;
            float radians = angle * Mathf.Deg2Rad;

            Vector3 position = new Vector3(
                Mathf.Sin(radians) * radius,
                wallHeight / 2f,
                Mathf.Cos(radians) * radius
            );

            GameObject segment =
                new GameObject("Boundary_" + i);

            segment.transform.SetParent(transform, false);
            segment.transform.localPosition = position;
            segment.transform.localRotation =
                Quaternion.Euler(0f, angle, 0f);

            NavMeshObstacle obstacle =
                segment.AddComponent<NavMeshObstacle>();

            obstacle.shape = NavMeshObstacleShape.Box;

            obstacle.size = new Vector3(
                segmentLength + 0.5f,
                wallHeight,
                wallThickness
            );

            obstacle.carving = true;
            obstacle.carveOnlyStationary = false;
        }
    }
}
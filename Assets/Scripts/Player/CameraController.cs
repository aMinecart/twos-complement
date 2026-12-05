using UnityEngine;

public class CameraController : MonoBehaviour
{
    public const float cameraCorrectionRatio = 0.05f;
    public const float cameraMinMoveDist = 0.01f;
    public static readonly Vector3 cameraBaseOffset = new Vector3(0, 0.5f, 0);

    private MovementController playerRef;
    [HideInInspector] public Vector3 offset;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRef = PlayerReference.Instance.GetComponent<MovementController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 targetPos = playerRef.transform.position + offset;
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            Vector3.Distance(transform.position, targetPos) * cameraCorrectionRatio + cameraMinMoveDist);

        transform.eulerAngles = new Vector3(-playerRef.lookInputDir.y, playerRef.lookInputDir.x, 0.0f);
    }
}

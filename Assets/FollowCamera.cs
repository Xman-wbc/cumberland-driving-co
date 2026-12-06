using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;         // The car or object to follow
    public Vector3 offset = new Vector3(0f, 5f, -10f); // Default position behind the target
    public float mouseSensitivity = 5f;
    public float distance = 10f;
    public float verticalRotationLimit = 80f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Update()
    {
        // Get mouse input
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Clamp the pitch (up and down angle)
        pitch = Mathf.Clamp(pitch, -verticalRotationLimit, verticalRotationLimit);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate rotation and position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 targetPosition = target.position - (rotation * Vector3.forward * distance) + Vector3.up * offset.y;

        transform.position = targetPosition;
        transform.LookAt(target.position + Vector3.up * offset.y);
    }
}

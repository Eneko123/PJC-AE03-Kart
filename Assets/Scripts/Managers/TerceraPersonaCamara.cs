using UnityEngine;

public class TerceraPersonaCamara : MonoBehaviour
{
    [SerializeField] private Transform target;          // Tu personaje
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 1.5f;       // Altura del punto al que mira
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 focusPoint = target.position + Vector3.up * height;
        Vector3 desiredPos = focusPoint - rotation * Vector3.forward * distance;

        // Evita que la cámara atraviese paredes
        if (Physics.Linecast(focusPoint, desiredPos, out RaycastHit hit, collisionLayers, QueryTriggerInteraction.Ignore))
            desiredPos = hit.point + hit.normal * 0.2f;

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        transform.LookAt(focusPoint);
    }
}
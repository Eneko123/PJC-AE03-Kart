using UnityEngine;
using UnityEngine.InputSystem;

public class TerceraPersonaCamara : MonoBehaviour
{
    [SerializeField] private Transform target;          // Tu personaje
    [SerializeField] private Vector3 pivot = new Vector3(0f, 1.5f, 0f);

    [SerializeField] private float distance = 6f;
    [SerializeField] private float minDist = 3f;
    [SerializeField] private float maxDist = 12f;
    [SerializeField] private float zoomSpeed = 0.5f;

    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float stickSensitivity = 120f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 70f;
    [SerializeField] private float startPitch = 20f;
    [SerializeField] private bool invertY = false;

    [SerializeField] private float smoothTime = 0.08f;
    [SerializeField] private float collision = 0.3f;
    [SerializeField] private LayerMask colMask = ~0;

    private InputAction mouse;
    private InputAction stick;
    private InputAction zoom;

    private float yaw;
    private float pitch;
    private Vector3 pivotVel;
    private Vector3 smoothPivot;
    private void Awake()
    {
        mouse = new InputAction("LookMouse", InputActionType.Value, "<Mouse>/delta");
        stick = new InputAction("LookStick", InputActionType.Value, "<Gamepad>/rightStick");
        zoom = new InputAction("Zoom", InputActionType.Value, "<Mouse>/scroll/y");
            
    }
    private void OnEnable()
    {
        mouse.Enable();
        stick.Enable();
        zoom.Enable();
    }
    private void OnDisable()
    {
        mouse.Disable();
        stick.Disable();
        zoom.Disable();
    }

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("TerceraPersonaCamara: asigna el coche en el campo Target.", this);
            enabled = false;
            return;
        }
        yaw = target.eulerAngles.y;
        pitch = startPitch;
        smoothPivot = target.position + pivot;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 m = mouse.ReadValue<Vector2>() * mouseSensitivity;
            yaw += m.x;
            pitch += invertY ? m.y : -m.y;
        }

        Vector2 s = stick.ReadValue<Vector2>() * stickSensitivity * Time.deltaTime;
        yaw += s.x;
        pitch += invertY ? s.y : -s.y;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        float scroll = zoom.ReadValue<float>();
        if (Mathf.Abs(scroll) > 0.01f)
        {
            distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomSpeed, minDist, maxDist);

        }
    }
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPivot = target.position + pivot;
        smoothPivot = Vector3.SmoothDamp(smoothPivot, targetPivot, ref pivotVel, smoothTime);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 dir = rot * Vector3.back;   


        float dist = distance;      //Para paredes pero no creo que haya paredes por si acaso
        RaycastHit[] hits = Physics.SphereCastAll(smoothPivot, collision, dir, distance, colMask, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit h in hits)
        {
            if (h.transform == target || h.transform.IsChildOf(target)) continue;
            if (h.distance < dist) dist = h.distance;
        }

        transform.position = smoothPivot + dir * dist;
        transform.rotation = rot;  
    }


}
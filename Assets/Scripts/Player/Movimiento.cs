
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Movimiento : MonoBehaviour
{
    [Header("Input")]
    public InputActionAsset controls; 
    public string actionMapName = "Car"; 

    [Header("Movement")]
    public float acceleration = 30f;
    public float reverseAcceleration = 15f;
    public float maxSpeed = 25f;
    public float maxReverseSpeed = 10f;
    public float brakeForce = 40f;
    public float decelerate = 8f;

    [Header("Direction")]
    public float turnSpeed = 100f;
    public float minTurnSpeed = 6f;
    public bool turnReverse = false;
    public bool mouseRot = true;
    public float mouseSensitivity = 0.005f;

    [Header("Grip")]
    public float grip = 10f;    //Cuanto m�s alto est� va a derrapar menos, vamos probando
    public float groundCheck = 0.15f;
    public LayerMask groundMask = ~0;

    [Header("Slope")]
    public float alignSpeed = 10f;  //Lo rapido que se inclina el kart con la pendiente
    public float extraRayo = 0.5f;  //Margen extra del rayo para detectar el suelo en las rampas

    private Rigidbody rb;
    private Collider col;

    private InputActionMap map;
    private InputAction moveAction;  
    private InputAction throttleAction; 
    private InputAction steerHoldAction; 
    private InputAction steerDeltaAction;

    private float throttleInput;
    private float steerInput;

    private Vector3 Vel
    {
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;   //Congelamos ya las rotaciones aqui 
        rb.centerOfMass = new Vector3(0f, -0.4f, 0f);   //Se pone mas bajo para mucha mas estabilidad como en todo 
    }

    private void OnEnable()
    {
        if (controls == null)
        {
            Debug.LogError("Movimiento: arrastra el asset CarControls al campo Controls.", this);
            enabled = false;
            return;
        }

        map = controls.FindActionMap(actionMapName, false);
        if (map == null)
        {
            Debug.LogError($"Movimiento: no existe el Action Map '{actionMapName}' en el asset.", this);
            enabled = false;
            return;
        }

        moveAction = map.FindAction("Move", false);
        throttleAction = map.FindAction("Throttle", false);
        steerHoldAction = map.FindAction("SteerHold", false);
        steerDeltaAction = map.FindAction("SteerDelta", false);

        if (moveAction == null || throttleAction == null || steerHoldAction == null || steerDeltaAction == null)
        {
            Debug.LogError("Movimiento: faltan acciones. Deben llamarse Move, Throttle, SteerHold y SteerDelta.", this);
            enabled = false;
            return;
        }

        map.Enable();
    }

    private void OnDisable()
    {
        if (map != null) map.Disable();
    }

    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();
        throttleInput = Mathf.Clamp(move.y + throttleAction.ReadValue<float>(), -1f, 1f);
        steerInput = move.x;

        if (mouseRot && steerHoldAction.IsPressed())
        {
            steerInput += steerDeltaAction.ReadValue<Vector2>().x * mouseSensitivity;
        }
        steerInput = Mathf.Clamp(steerInput, -1f, 1f);
        
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        //El rayo va hacia abajo del kart (no del mundo) para que funcione en las rampas
        RaycastHit hit;
        bool Grounded = Physics.Raycast(col.bounds.center, -transform.up, out hit, col.bounds.extents.y + groundCheck + extraRayo, groundMask, QueryTriggerInteraction.Ignore);

        Vector3 local = transform.InverseTransformDirection(Vel);

        if (Grounded)
        {
            if (throttleInput > 0.01f)
            {
                if (local.z < 0f)                   //si va hacia atras hace que frene
                {
                    local.z += brakeForce * dt;
                }
                else if (local.z < maxSpeed)
                {
                    local.z += throttleInput * acceleration * dt;
                }
            }
            else if (throttleInput < -0.01f)
            {
                if (local.z > 0f)                   //frenar si va hacia alante
                {
                    local.z -= brakeForce * dt;
                }
                else if (local.z > -maxReverseSpeed)
                {
                    local.z += throttleInput * reverseAcceleration * dt;
                }
            }
            else
            {
                local.z = Mathf.MoveTowards(local.z, 0f, decelerate * dt);
            }
            local.z = Mathf.Clamp(local.z, -maxReverseSpeed, maxSpeed);

            local.x = Mathf.Lerp(local.x, 0f, grip * dt);   //baja el deslizamiento pone agarre

            Vel = transform.TransformDirection(local);
        }
        //Rotacion final: empezamos con la actual y le sumamos inclinacion y giro
        Quaternion rotacion = rb.rotation;

        //Inclinacion segun la pendiente del suelo
        //Solo se inclina si la pendiente es razonable (menos de 45 grados)
        if (Grounded && Vector3.Angle(hit.normal, Vector3.up) < 45f)
        {
            Debug.DrawRay(hit.point, hit.normal * 2f, Color.red);

            Quaternion inclinacion = Quaternion.FromToRotation(transform.up, hit.normal) * rb.rotation;
            rotacion = Quaternion.Slerp(rb.rotation, inclinacion, alignSpeed * dt);
        }
        //direction
        bool reversing = throttleInput < -0.01f;
        bool canSteer = Grounded && Mathf.Abs(local.z) > minTurnSpeed && (turnReverse || !reversing);

        if (canSteer)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(local.z) / maxSpeed + 0.3f);
            float dir = local.z >= 0f ? 1f : -1f;
            float angle = steerInput * turnSpeed * speedFactor * dir * dt;
            rotacion = rotacion * Quaternion.Euler(0f, angle, 0f);
        }

        //Un solo MoveRotation con todo junto
        rb.MoveRotation(rotacion);
    }
    
}


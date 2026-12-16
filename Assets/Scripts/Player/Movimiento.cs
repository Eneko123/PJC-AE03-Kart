using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]


public class Movimiento : MonoBehaviour
{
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
    public float grip = 10f;    //Cuanto más alto esté va a derrapar menos, vamos probando
    public float groundCheck = 0.15f;
    public LayerMask groundMask = ~0;

    [Header("Slope")]
    public float alignSpeed = 10f;  //Lo rapido que se inclina el kart con la pendiente
    public float extraRayo = 0.5f;  //Margen extra del rayo para detectar el suelo en las rampas

    private Rigidbody rb;
    private Collider col;

    //Las creo x código, pongo aqui lo que es cada cosa
    private InputAction moveAction;     // WASD - flechas - stick izq
    private InputAction triggerAction;  //mando: rt-lt
    private InputAction mouseHoldAction;    //rmb
    private InputAction mouseDeltaAction;

    private float throttleInput;
    private float steerInput;

    private Vector3 Vel
    {
#if UNITY_6000_0_OR_NEWER
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
#else
        get => rb.velocity;
        set => rb.velocity = value;
#endif
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;   //La fisica no lo vuelca, la inclinacion la hacemos nosotros en FixedUpdate
        rb.centerOfMass = new Vector3(0f, -0.4f, 0f);   //Se pone mas bajo para mucha mas estabilidad como en todo 

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddBinding("<Gamepad>/leftStick");

        triggerAction = new InputAction("Trigger", InputActionType.Value);
        triggerAction.AddCompositeBinding("1DAxis").With("Positive", "<Gamepad>/rightTrigger").With("Negative", "<Gamepad>/leftTrigger");

        mouseHoldAction = new InputAction("MouseHold", InputActionType.Button, "<Mouse>/rightButton");

        mouseDeltaAction = new InputAction("MouseDelta", InputActionType.Value, "<Mouse>/delta");
    }
    private void OnEnable()
    {
        moveAction.Enable();
        triggerAction.Enable();
        mouseDeltaAction.Enable();
        mouseHoldAction.Enable();

    }
    private void OnDisable()
    {
        moveAction.Disable();
        triggerAction.Disable();
        mouseDeltaAction.Disable();
        mouseHoldAction.Disable();
    }


    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();
        throttleInput = Mathf.Clamp(move.y + triggerAction.ReadValue<float>(), -1f, 1f);
        steerInput = move.x;

        if (mouseRot && mouseHoldAction.IsPressed())
        {
            steerInput += mouseDeltaAction.ReadValue<Vector2>().x * mouseSensitivity;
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
                if (local.z < 0f)                   //si va hacia atrasd hace que frene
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
                if (local.z > 0f)           //frenar si va hacia alante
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
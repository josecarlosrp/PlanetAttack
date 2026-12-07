using UnityEngine;

public class PlayerSpaceship : MonoBehaviour
{
    [Header("Velocidad")]
    [SerializeField] float minSpeed = 0f;        // Velocidad mínima (siempre va hacia adelante)
    [SerializeField] float maxSpeed = 80f;
    [SerializeField] float acceleration = 15f;    // Qué tan rápido acelera con W
    [SerializeField] float deceleration = 10f;    // Qué tan rápido frena con S

    [Header("Rotación")]
    [SerializeField] float pitchSpeed = 90f;      // Mouse Y — subir/bajar morro
    [SerializeField] float yawSpeed = 60f;        // Mouse X — izquierda/derecha
    [SerializeField] float rollSpeed = 120f;      // Q/E — inclinar alas

    [Header("Sensación de vuelo")]
    [SerializeField] float turnDragAtHighSpeed = 0.4f;  // Giro más lento a alta velocidad
    [SerializeField] float angularDamping = 0.88f;      // Amortiguación de rotación

    [Header("Banking visual")]
    [SerializeField] Transform shipMesh;
    [SerializeField] float bankAngle = 30f;
    [SerializeField] float bankSpeed = 6f;

    Rigidbody rb;
    float currentSpeed;
    float mouseX;
    float mouseY;
    float rollInput;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.drag = 0f;
        rb.angularDrag = 0f;
        currentSpeed = minSpeed;  // Arranca ya con velocidad mínima
    }

    void Update()
    {
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");
        rollInput = 0f;
        if (Input.GetKey(KeyCode.Q)) rollInput = 1f;
        if (Input.GetKey(KeyCode.E)) rollInput = -1f;

        HandleThrottle();
        HandleBanking();
    }

    void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();
        ApplyAngularDamping();
    }

    void HandleThrottle()
    {
        if (Input.GetKey(KeyCode.W))
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        else if (Input.GetKey(KeyCode.S))
            currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, deceleration * Time.deltaTime);

        // Giro suave con A y D
        float horizontal = Input.GetAxis("Horizontal");
        if (Mathf.Abs(horizontal) > 0.01f)
        {
            Quaternion yawRotation = Quaternion.Euler(0f, horizontal * yawSpeed * 0.4f * Time.deltaTime, 0f);
            rb.MoveRotation(rb.rotation * yawRotation);
        }
    }

    void HandleMovement()
    {
        // Siempre vuela hacia adelante a currentSpeed — como el Lazer
        rb.velocity = transform.forward * currentSpeed;
    }

    void HandleRotation()
    {
        float speedFactor = Mathf.Lerp(1f, turnDragAtHighSpeed, currentSpeed / maxSpeed);

        float pitch = mouseY * pitchSpeed * speedFactor * Time.fixedDeltaTime; // invertido: sin el -1
        float yaw = mouseX * yawSpeed * speedFactor * Time.fixedDeltaTime;
        float roll = rollInput * rollSpeed * Time.fixedDeltaTime;

        Quaternion deltaRotation = Quaternion.Euler(pitch, yaw, roll);
        rb.MoveRotation(rb.rotation * deltaRotation);
    }

    void ApplyAngularDamping()
    {
        rb.angularVelocity *= angularDamping;
    }

    void HandleBanking()
    {
        if (shipMesh == null) return;

        // Inclina el modelo visualmente al girar con el mouse
        float targetBank = -mouseX * bankAngle;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetBank);
        shipMesh.localRotation = Quaternion.Lerp(
            shipMesh.localRotation,
            targetRot,
            bankSpeed * Time.deltaTime
        );
    }

    // Getter para el HUD después
    public float GetSpeedPercent() => currentSpeed / maxSpeed;
    public float GetCurrentSpeed() => currentSpeed;
}
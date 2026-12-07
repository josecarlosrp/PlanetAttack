using UnityEngine;

public class B2Controller : MonoBehaviour
{
    [Header("Movimiento")]
    public float thrust = 60000f;
    public float torque = 500f;
    public float maxSpeed = 80f;
    public float minAltitude = 20f;

    [Header("Combate")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 120f;
    public float fireRate = 0.2f;
    public float shootingAngle = 20f;
    public float damage = 15f;

    [Header("Misiles")]
    public GameObject missilePrefab;
    public Transform missilePoint;
    public float missileFireRate = 4f;    // Cada cuánto lanza un misil
    public float missileRange = 150f;  // Rango máximo para lanzar misil
    public float missileDamage = 80f;
    float nextMissileTime = 0f;

    [Header("Distancia")]
    public float minRange = 40f;
    public float maxRange = 200f;
    public float preferredRange = 100f;

    [Header("Evasión")]
    public float obstacleCheckDistance = 50f;
    public float groundCheckDistance = 40f;
    public float separationRadius = 30f;

    Transform player;
    Rigidbody rb;
    Rigidbody playerRb;
    AudioSource engineAudio;
    float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerRb = p.GetComponent<Rigidbody>();
        }

        engineAudio = gameObject.AddComponent<AudioSource>();
        engineAudio.clip = AudioManager.Instance?.droneSound;
        engineAudio.loop = true;
        engineAudio.spatialBlend = 1f;
        engineAudio.maxDistance = 300f;
        if (engineAudio.clip != null) engineAudio.Play();
    }
    void Update()
    {
        if (player == null) return;

        // Cañón
        if (IsAimingAtPlayer() && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        // Misiles
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= missileRange && Time.time >= nextMissileTime)
        {
            ShootMissile();
            nextMissileTime = Time.time + missileFireRate;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        AvoidObstacles();
        HandleMovement();
        ClampSpeed();
    }

    // ── Movimiento ───────────────────────────────────────────

    void HandleMovement()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        Vector3 targetPos;

        if (dist < minRange)
        {
            // Muy cerca — se aleja
            Vector3 awayDir = (transform.position - player.position).normalized;
            targetPos = transform.position + awayDir * 100f;
        }
        else
        {
            // Persigue al jugador directo
            targetPos = player.position;
        }

        targetPos.y = Mathf.Max(targetPos.y, minAltitude + 5f);

        SteerTowards(targetPos);
        ApplyThrust();
    }

    void SteerTowards(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion delta = targetRotation * Quaternion.Inverse(transform.rotation);

        delta.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;

        rb.AddTorque(axis * angle * torque * Time.fixedDeltaTime);
    }

    void ApplyThrust()
    {
        rb.AddRelativeForce(Vector3.forward * thrust);
    }

    void ClampSpeed()
    {
        if (rb.velocity.magnitude > maxSpeed)
            rb.velocity = rb.velocity.normalized * maxSpeed;
    }

    // ── Evasión ──────────────────────────────────────────────

    void AvoidObstacles()
    {
        Vector3 avoidance = Vector3.zero;

        Vector3[] directions = {
            Vector3.down,
            transform.forward,
            transform.forward + Vector3.up    * 0.5f,
            transform.forward + Vector3.right * 0.5f,
            transform.forward - Vector3.right * 0.5f,
            transform.forward - Vector3.up    * 0.5f,
        };

        float[] distances = {
            groundCheckDistance,
            obstacleCheckDistance,
            obstacleCheckDistance * 0.7f,
            obstacleCheckDistance * 0.6f,
            obstacleCheckDistance * 0.6f,
            obstacleCheckDistance * 0.7f,
        };

        for (int i = 0; i < directions.Length; i++)
        {
            if (!Physics.Raycast(transform.position, directions[i], out RaycastHit hit, distances[i]))
                continue;

            if (hit.collider.CompareTag("Player")) continue;
            if (hit.collider.CompareTag("Bullet")) continue;
            if (hit.collider.CompareTag("Boss")) continue;
            if (hit.collider.CompareTag("Drone")) continue;
            if (hit.collider.name.Contains("Missile")) continue;

            float urgency = 1f - (hit.distance / distances[i]);
            Vector3 pushDir = -directions[i];

            if (i == 0)
            {
                urgency *= 4f;
                pushDir = Vector3.up;
            }

            avoidance += pushDir * urgency;
        }

        if (avoidance != Vector3.zero)
            rb.AddForce(avoidance.normalized * thrust * Time.fixedDeltaTime * 3f);
    }

    // ── Combate con predicción ───────────────────────────────

    Vector3 GetInterceptPoint()
    {
        if (playerRb == null) return player.position;

        float distance = Vector3.Distance(firePoint.position, player.position);
        float timeToHit = distance / bulletSpeed;
        return player.position + playerRb.velocity * timeToHit;
    }

    bool IsAimingAtPlayer()
    {
        Vector3 interceptPoint = GetInterceptPoint();
        Vector3 dirToIntercept = (interceptPoint - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToIntercept);
        return angle < shootingAngle;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        Vector3 interceptPoint = GetInterceptPoint();
        Vector3 shootDir = (interceptPoint - firePoint.position).normalized;
        Quaternion shootRotation = Quaternion.LookRotation(shootDir);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, shootRotation);
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            bulletRb.useGravity = false;
            bulletRb.velocity = shootDir * bulletSpeed;
        }

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.damage = damage;

        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.shootSound, firePoint.position, 0.4f);

        Destroy(bullet, 5f);
    }

    void ShootMissile()
    {
        if (missilePrefab == null || missilePoint == null) return;

        GameObject missile = Instantiate(missilePrefab, missilePoint.position, missilePoint.rotation);
        Missile missileScript = missile.GetComponent<Missile>();

        if (missileScript != null)
        {
            missileScript.SetTarget(player);
            missileScript.damage = missileDamage;
        }

        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.missileSound, missilePoint.position, 0.8f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, maxRange);
    }
}
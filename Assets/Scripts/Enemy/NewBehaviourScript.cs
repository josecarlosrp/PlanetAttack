using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [Header("Movimiento")]
    public float thrust = 50000f;
    public float torque = 300f;
    public float maxSpeed = 60f;
    public float minAltitude = 15f;   // Altura mínima sobre el suelo

    [Header("Patrullaje")]
    public float patrolRadius = 80f;   // Radio de patrullaje alrededor del spawn
    public float waypointReachedDistance = 20f;

    [Header("Detección")]
    public float detectionRange = 150f;
    public float combatRange = 80f;   // Distancia a la que dispara

    [Header("Separación entre cazas")]
    public float separationRadius = 25f;  // Distancia mínima entre cazas
    public float separationForce = 2f;   // Fuerza de separación

    [Header("Combate")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 100f;
    public float fireRate = 0.8f;
    public float shootingAngle = 20f;

    [Header("Referencias")]
    public Transform player;

    // Estados
    enum State { Patrolling, Chasing, Attacking }
    State currentState = State.Patrolling;

    Rigidbody rb;
    AudioSource engineAudio;
    Vector3 spawnPosition;
    Vector3 currentWaypoint;
    float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        spawnPosition = transform.position;

        // Busca al jugador automáticamente
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Sonido de motor en loop 3D
        engineAudio = gameObject.AddComponent<AudioSource>();
        engineAudio.clip = AudioManager.Instance?.droneSound;
        engineAudio.loop = true;
        engineAudio.spatialBlend = 1f;
        engineAudio.maxDistance = 200f;
        if (engineAudio.clip != null) engineAudio.Play();

        SetNewWaypoint();
    }

    void Update()
    {
        if (player == null) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // Máquina de estados
        if (distToPlayer <= combatRange)
            currentState = State.Attacking;
        else if (distToPlayer <= detectionRange)
            currentState = State.Chasing;
        else
            currentState = State.Patrolling;

        // Disparo en Update
        if (currentState == State.Attacking && IsAimingAtPlayer() && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        AvoidObstacles();
        ApplySeparation();

        switch (currentState)
        {
            case State.Patrolling: Patrol(); break;
            case State.Chasing: Chase(); break;
            case State.Attacking: Attack(); break;
        }

        ClampSpeed();
    }

    // ============== Comportamientos =================================================

    void Patrol()
    {
        // Vuela hacia el waypoint actual
        SteerTowards(currentWaypoint);
        ApplyThrust(0.6f); // Velocidad reducida al patrullar

        // Cuando llega al waypoint genera uno nuevo
        if (Vector3.Distance(transform.position, currentWaypoint) < waypointReachedDistance)
            SetNewWaypoint();
    }

    void Chase()
    {
        SteerTowards(player.position);
        ApplyThrust(1f);
    }

    void Attack()
    {
        // Apunta al jugador pero mantiene distancia de combate
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // Si está muy cerca se aleja un poco
        Vector3 targetPos = distToPlayer < combatRange * 0.5f
            ? transform.position - dirToPlayer * combatRange
            : player.position;

        SteerTowards(targetPos);
        ApplyThrust(1f);
    }

    // ?? Movimiento ???????????????????????????????????????????

    void SteerTowards(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion deltaRotation = targetRotation * Quaternion.Inverse(transform.rotation);

        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;

        rb.AddTorque(axis * angle * torque * Time.fixedDeltaTime);
    }

    void ApplyThrust(float factor = 1f)
    {
        rb.AddRelativeForce(Vector3.forward * thrust * factor);
    }

    void ClampSpeed()
    {
        if (rb.velocity.magnitude > maxSpeed)
            rb.velocity = rb.velocity.normalized * maxSpeed;
    }

    // ?? Sistemas de seguridad ????????????????????????????????

    void AvoidObstacles()
    {
        Vector3 avoidance = Vector3.zero;
        float pushForce = thrust * Time.fixedDeltaTime;

        // Raycast en 6 direcciones
        Vector3[] directions = {
        Vector3.down,                    // Suelo
        transform.forward,               // Frente
        transform.forward + Vector3.up,  // Frente arriba
        transform.right,                 // Derecha
        -transform.right,                // Izquierda
        transform.forward - Vector3.up,  // Frente abajo
    };

        float[] distances = {
        minAltitude * 2f,  // Suelo — más sensible
        40f,               // Frente
        30f,               // Frente arriba
        20f,               // Derecha
        20f,               // Izquierda
        30f,               // Frente abajo
    };

        for (int i = 0; i < directions.Length; i++)
        {
            if (Physics.Raycast(transform.position, directions[i], out RaycastHit hit, distances[i]))
            {
                // Ignora otros cazas enemigos
                if (hit.collider.GetComponentInParent<EnemyShip>() != null) continue;
                if (hit.collider.CompareTag("Drone")) continue;

                // Fuerza de alejamiento proporcional a la cercanía
                float urgency = 1f - (hit.distance / distances[i]);
                Vector3 pushDir = -directions[i];

                // El suelo empuja más fuerte
                if (i == 0) urgency *= 3f;

                avoidance += pushDir * urgency;
            }
        }

        if (avoidance != Vector3.zero)
            rb.AddForce(avoidance.normalized * pushForce * 2f);
    }

    void ApplySeparation()
    {
        // Busca otros cazas enemigos cercanos y se aleja de ellos
        Collider[] nearby = Physics.OverlapSphere(transform.position, separationRadius);
        foreach (Collider col in nearby)
        {
            if (col.gameObject == gameObject) continue;

            EnemyShip otherShip = col.GetComponentInParent<EnemyShip>();
            if (otherShip == null) continue;

            // Dirección de alejamiento
            Vector3 awayDir = (transform.position - col.transform.position).normalized;
            float distance = Vector3.Distance(transform.position, col.transform.position);
            float strength = 1f - (distance / separationRadius); // Más fuerte cuando más cerca

            rb.AddForce(awayDir * thrust * strength * separationForce * Time.fixedDeltaTime);
        }
    }

    // ?? Combate ??????????????????????????????????????????????

    bool IsAimingAtPlayer()
    {
        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle < shootingAngle;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            bulletRb.useGravity = false;
            bulletRb.velocity = transform.forward * bulletSpeed;
        }

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.damage = 10f;

        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.shootSound, transform.position, 0.4f);

        Destroy(bullet, 5f);
    }

    // ?? Utilidades ???????????????????????????????????????????

    void SetNewWaypoint()
    {
        // Genera un punto aleatorio dentro del radio de patrullaje
        Vector3 randomOffset = new Vector3(
            Random.Range(-patrolRadius, patrolRadius),
            Random.Range(-patrolRadius * 0.3f, patrolRadius * 0.3f), // Variación vertical limitada
            Random.Range(-patrolRadius, patrolRadius)
        );

        currentWaypoint = spawnPosition + randomOffset;

        // Asegura que el waypoint esté sobre el suelo mínimo
        currentWaypoint.y = Mathf.Max(currentWaypoint.y, minAltitude + 5f);
    }

    void OnDrawGizmosSelected()
    {
        // Radio de patrullaje
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);

        // Radio de detección
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Radio de combate
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, combatRange);

        // Radio de separación
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, separationRadius);

        // Línea al waypoint actual
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, currentWaypoint);
    }
}
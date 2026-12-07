using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    [Header("Movimiento")]
    public float thrust = 15000f;
    public float torque = 200f;
    public float maxSpeed = 80f;

    [Header("Combate")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 100f;
    public float fireRate = 0.5f;
    public float shootingAngle = 15f;   // Grados de precisión para disparar

    [Header("Referencia")]
    public Transform player;

    Rigidbody rb;
    float nextFireTime = 0f;
    AudioSource droneAudio;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Busca al jugador automáticamente si no está asignado
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Sonido de motor en loop
        droneAudio = gameObject.AddComponent<AudioSource>();
        droneAudio.clip = AudioManager.Instance?.droneSound;
        droneAudio.loop = true;
        droneAudio.spatialBlend = 1f;  // Sonido 3D — más fuerte cuando está cerca
        droneAudio.maxDistance = 150f;
        droneAudio.Play();
    }

    void FixedUpdate()
    {
        if (player == null) return;

        RotateTowardsPlayer();
        ApplyThrust();
        ClampSpeed();
    }

    void Update()
    {
        if (player == null) return;

        if (IsAimingAtPlayer() && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void RotateTowardsPlayer()
    {
        // Dirección hacia el jugador
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Aplica torque suave hacia el jugador
        Quaternion deltaRotation = targetRotation * Quaternion.Inverse(transform.rotation);
        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);

        if (angle > 180f) angle -= 360f;
        rb.AddTorque(axis * angle * torque * Time.fixedDeltaTime);
    }

    void ApplyThrust()
    {
        // Siempre empuja hacia adelante
        rb.AddRelativeForce(Vector3.forward * thrust);
    }

    void ClampSpeed()
    {
        if (rb.velocity.magnitude > maxSpeed)
            rb.velocity = rb.velocity.normalized * maxSpeed;
    }

    bool IsAimingAtPlayer()
    {
        // Verifica si el drone está apuntando al jugador dentro del ángulo permitido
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

        // Asigna daño a la bala
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.damage = 5f;

        Destroy(bullet, 5f);
    }

    // Dibuja línea hacia el jugador en el editor
    void OnDrawGizmosSelected()
    {
        if (player == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, player.position);
    }
}
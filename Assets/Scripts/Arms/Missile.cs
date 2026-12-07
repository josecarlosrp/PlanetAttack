using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 60f;
    public float turnSpeed = 1.5f;
    public float lifetime = 6f;

    [Header("Daño")]
    public float damage = 100f;
    public float explosionRadius = 5f;

    [Header("Explosión")]
    public GameObject explosionPrefab;

    Transform target;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        Destroy(gameObject, lifetime);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void FixedUpdate()
    {
        if (target == null)
        {
            rb.velocity = transform.forward * speed;
            return;
        }

        // Gira hacia el objetivo
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        rb.velocity = transform.forward * speed;
    }

    [Header("Origen")]
    public bool fromPlayer = false;  // true = misil del jugador, false = misil del B2
    void OnTriggerEnter(Collider other)
    {
        if (fromPlayer)
        {
            // Misil del jugador — ignora aliados
            if (other.CompareTag("Player")) return;
            if (other.CompareTag("Bullet")) return;
            if (other.name.Contains("Missile")) return;
        }
        else
        {
            // Misil del B2 — ignora enemigos
            if (other.CompareTag("Turret")) return;
            if (other.CompareTag("Drone")) return;
            if (other.CompareTag("Boss")) return;
            if (other.CompareTag("Enemy")) return;
            if (other.CompareTag("Bullet")) return;
            if (other.name.Contains("Missile")) return;
        }

        Explode();
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 3f);
        }

        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.explosionSound, transform.position, 1f);

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hits)
        {
            if (fromPlayer)
            {
                // Misil del jugador — daña enemigos
                if (hit.CompareTag("Player")) continue;

                Health health = hit.GetComponentInParent<Health>();
                if (health != null) health.TakeDamage(damage);
            }
            else
            {
                // Misil del B2 — solo daña al jugador
                if (hit.CompareTag("Player"))
                {
                    PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
                    if (ph != null) ph.TakeDamage(damage);
                }
            }
        }

        Destroy(gameObject);
    }
}
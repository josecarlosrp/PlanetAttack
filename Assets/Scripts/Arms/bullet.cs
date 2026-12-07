using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Configuración")]
    public float speed = 150f;
    public float lifetime = 3f;
    public float damage = 25f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.velocity = transform.forward * speed;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignora colisión entre enemigos
        if (other.CompareTag("Enemy")) return;

        // Ignora colisión con la propia bala o su origen
        if (other.CompareTag("Bullet")) return;

        Debug.Log("Bala tocó: " + other.gameObject.name + " | tag: " + other.tag);

        // Busca PlayerHealth subiendo por la jerarquía
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Busca Health subiendo por la jerarquía
        Health health = other.GetComponentInParent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Destroy(gameObject);
    }

}
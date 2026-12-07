using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    public float checkDistance = 1f;

    [Header("Explosión")]
    public GameObject explosionPrefab;

    PlayerHealth playerHealth;
    bool isDead = false;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (isDead) return;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, checkDistance))
        {
            // Ignora la propia nave y sus hijos
            if (hit.collider.transform.IsChildOf(transform)) return;
            if (hit.collider.CompareTag("Player")) return;

            // Ignora balas y misiles
            if (hit.collider.CompareTag("Bullet")) return;
            if (hit.collider.name.Contains("Missile")) return;
            if (hit.collider.name.Contains("Missle")) return; // por si tiene typo

            // Ignora enemigos
            if (hit.collider.CompareTag("Turret")) return;
            if (hit.collider.CompareTag("Drone")) return;

            Debug.Log("Suelo detectado: " + hit.collider.name);
            Die();
        }

    }

    void Die()
    {
        isDead = true;

        // Explosión en la posición de impacto
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 3f);
        }

        // Sonido de explosión
        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.explosionSound, transform.position, 1f);

        Destroy(gameObject);

        // Llama al GameOver directamente desde el GameManager
        GameManager.Instance.GameOver();
    }

    void CallGameOver()
    {
        GameManager.Instance.GameOver();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * checkDistance);
    }
}
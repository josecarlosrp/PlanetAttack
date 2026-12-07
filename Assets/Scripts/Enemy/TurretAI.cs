using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretAI : MonoBehaviour
{
    [Header("Referencias")]
    public Transform turretBase;
    public Transform gunBarrelLeft;
    public Transform gunBarrelRight;
    public Transform firePointLeft;
    public Transform firePointRight;
    public GameObject bulletPrefab;

    [Header("Configuración")]
    public float detectionRange = 200f;
    public float shootingRange = 120f;
    public float rotationSpeed = 60f;
    public float fireRate = 1.5f;
    public float bulletSpeed = 70f;

    public float damage = 10f;

    Transform player;
    float nextFireTime = 0f;
    bool shootFromLeft = true;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return; // Fuera de rango, no hace nada

        // Apunta siempre que el jugador esté en rango
        AimAtPlayer();

        // Dispara solo si está en rango de disparo
        if (dist <= shootingRange && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void AimAtPlayer()
    {
        // Giro horizontal
        Vector3 dir = player.position - turretBase.position;
        dir.y = 0f;
        turretBase.rotation = Quaternion.RotateTowards(
            turretBase.rotation,
            Quaternion.LookRotation(dir),
            rotationSpeed * Time.deltaTime
        );

        // Giro vertical de ambos cañones
        AimBarrel(gunBarrelLeft);
        AimBarrel(gunBarrelRight);
    }

    void AimBarrel(Transform barrel)
    {
        Vector3 localDir = barrel.parent.InverseTransformDirection(
            (player.position - barrel.position).normalized
        );
        float pitch = Mathf.Clamp(-Mathf.Atan2(localDir.y, localDir.z) * Mathf.Rad2Deg, -60f, 10f);
        barrel.localRotation = Quaternion.RotateTowards(
            barrel.localRotation,
            Quaternion.Euler(pitch, 0f, 0f),
            rotationSpeed * Time.deltaTime
        );
    }

    void Shoot()
    {
        Transform fp = shootFromLeft ? firePointLeft : firePointRight;
        shootFromLeft = !shootFromLeft;

        GameObject bullet = Instantiate(bulletPrefab, fp.position, fp.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.velocity = fp.forward * bulletSpeed;
        }

        // Pasa el daño a la bala
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.damage = damage;

        AudioManager.Instance?.PlaySoundAt(AudioManager.Instance.turretShootSound, fp.position, 0.7f);

        Destroy(bullet, 5f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}
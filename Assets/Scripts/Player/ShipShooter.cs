using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class ShipShooter : MonoBehaviour
{
    [Header("Balas")]
    public GameObject bulletPrefab;
    public Transform firePointLeft;
    public Transform firePointRight;
    public float fireRate = 0.12f;

    [Header("Misiles")]
    public GameObject missilePrefab;
    public Transform missilePoint;      
    public float missileFireRate = 0.8f;
    public int maxMissiles = 10;

    int currentMissiles;
    float nextFireTime = 0f;
    float nextMissileTime = 0f;
    bool shootFromLeft = true;

    void Start()
    {
        currentMissiles = maxMissiles;
    }

    void Update()
    {
        // Balas - Click izquierdo
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            ShootBullet();
            nextFireTime = Time.time + fireRate;
        }

        // Misiles - Click derecho
        if (Input.GetMouseButtonDown(1) && Time.time >= nextMissileTime)
        {
            ShootMissile();
            nextMissileTime = Time.time + missileFireRate;
        }
    }

    void ShootBullet()
    {
        Transform firePoint = shootFromLeft ? firePointLeft : firePointRight;
        shootFromLeft = !shootFromLeft;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        AudioManager.Instance?.PlaySound(AudioManager.Instance.shootSound, 0.6f);
    }


    void ShootMissile()
    {
        if (currentMissiles <= 0)
        {
            Debug.Log("Sin misiles!");
            return;
        }

        // Busca el enemigo más cercano
        Transform target = FindClosestEnemy();

        GameObject missile = Instantiate(missilePrefab, missilePoint.position, missilePoint.rotation);
        Missile missileScript = missile.GetComponent<Missile>();

        if (missileScript != null)
        {
            missileScript.SetTarget(target);
            missileScript.fromPlayer = true;  // es del jugador
        }

        AudioManager.Instance?.PlaySound(AudioManager.Instance.missileSound, 0.8f);
        currentMissiles--;
        Debug.Log("Misiles restantes: " + currentMissiles);
    }

    Transform FindClosestEnemy()
    {
        // Busca enemigos con todos los tags posibles
        List<GameObject> allEnemies = new List<GameObject>();
        allEnemies.AddRange(GameObject.FindGameObjectsWithTag("Turret"));
        allEnemies.AddRange(GameObject.FindGameObjectsWithTag("Drone"));
        allEnemies.AddRange(GameObject.FindGameObjectsWithTag("Boss"));
        allEnemies.AddRange(GameObject.FindGameObjectsWithTag("Enemy"));

        Transform closest = null;
        float minDistance = Mathf.Infinity;
        Camera cam = Camera.main;

        foreach (GameObject enemy in allEnemies)
        {
            // Distancia desde el centro de la pantalla al enemigo
            Vector3 screenPos = cam.WorldToViewportPoint(enemy.transform.position);

            // Ignora enemigos detrás de la cámara
            if (screenPos.z < 0) continue;

            // Distancia al centro de la pantalla (0.5, 0.5)
            float screenDist = Vector2.Distance(
                new Vector2(screenPos.x, screenPos.y),
                new Vector2(0.5f, 0.5f)
            );

            // También considera distancia real para no seleccionar enemigos muy lejanos
            float worldDist = Vector3.Distance(transform.position, enemy.transform.position);
            if (worldDist > 500f) continue;

            // Combina ambas distancias — prioriza lo que está en el centro de pantalla
            float score = screenDist * 2f + (worldDist / 500f);

            if (score < minDistance)
            {
                minDistance = score;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    public void AddMissiles(int amount)
    {
        currentMissiles = Mathf.Min(currentMissiles + amount, maxMissiles);
    }

    // Para mostrarlo en el HUD después
    public int GetCurrentMissiles() => currentMissiles;
    public int GetMaxMissiles() => maxMissiles;
}
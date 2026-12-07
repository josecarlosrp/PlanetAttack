using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Radar : MonoBehaviour
{
    [Header("Referencias")]
    public RectTransform radarCircle;
    public Transform player;

    [Header("Prefabs UI")]
    public GameObject droneBlipPrefab;    // Punto cazas
    public GameObject turretBlipPrefab;   // Punto torretas
    public GameObject bossBlipPrefab;     // Punto B2
    public GameObject missileBlipPrefab;  // Punto misiles

    [Header("Configuración")]
    public float radarRange = 300f;  // Distancia máxima que detecta
    public float radarRadius = 60f;   // Radio visual del círculo en pantalla

    List<GameObject> activeBlips = new List<GameObject>();

    void Update()
    {
        // Limpia blips anteriores
        foreach (GameObject blip in activeBlips)
            Destroy(blip);
        activeBlips.Clear();

        // Busca todos los enemigos
        DrawBlips("Drone", droneBlipPrefab);
        DrawBlips("Turret", turretBlipPrefab);
        DrawBlips("Boss", bossBlipPrefab);
        DrawMissileBlips();
    }

    void DrawBlips(string tag, GameObject blipPrefab)
    {
        if (blipPrefab == null) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(tag);

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(player.position, enemy.transform.position);
            if (dist > radarRange) continue;

            // Posición relativa al jugador en el plano XZ
            Vector3 relativePos = enemy.transform.position - player.position;

            // Rota según la orientación del jugador (el radar gira con la nave)
            float angle = Mathf.Atan2(relativePos.x, relativePos.z) - Mathf.Atan2(player.forward.x, player.forward.z);
            float distance = Mathf.Clamp(dist / radarRange, 0f, 1f);

            // Convierte a posición en el círculo del radar
            float blipX = Mathf.Sin(angle) * distance * radarRadius;
            float blipY = Mathf.Cos(angle) * distance * radarRadius;

            // Instancia el blip dentro del radar
            GameObject blip = Instantiate(blipPrefab, radarCircle);
            blip.GetComponent<RectTransform>().anchoredPosition = new Vector2(blipX, blipY);
            activeBlips.Add(blip);
        }
    }
    void DrawMissileBlips()
    {
        if (missileBlipPrefab == null) return;

        // Busca todos los misiles activos en escena
        Missile[] missiles = FindObjectsByType<Missile>(FindObjectsSortMode.None);

        foreach (Missile missile in missiles)
        {
            if (missile == null) continue;

            // Solo muestra misiles enemigos (del B2)
            if (missile.fromPlayer) continue;

            float dist = Vector3.Distance(player.position, missile.transform.position);
            if (dist > radarRange) continue;

            Vector3 relativePos = missile.transform.position - player.position;
            float angle = Mathf.Atan2(relativePos.x, relativePos.z) - Mathf.Atan2(player.forward.x, player.forward.z);
            float distance = Mathf.Clamp(dist / radarRange, 0f, 1f);

            float blipX = Mathf.Sin(angle) * distance * radarRadius;
            float blipY = Mathf.Cos(angle) * distance * radarRadius;

            GameObject blip = Instantiate(missileBlipPrefab, radarCircle);
            blip.GetComponent<RectTransform>().anchoredPosition = new Vector2(blipX, blipY);
            activeBlips.Add(blip);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Configuración")]
    public int missilesAmount = 3;
    public float rotationSpeed = 90f;   // Gira sobre sí misma
    public float bobSpeed = 2f;         // Sube y baja
    public float bobHeight = 0.5f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Rotación continua
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Efecto de flotación
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        ShipShooter shooter = other.GetComponentInParent<ShipShooter>();
        if (shooter == null) return;

        // Solo recoge si no tiene misiles completos
        if (shooter.GetCurrentMissiles() >= shooter.GetMaxMissiles()) return;

        shooter.AddMissiles(missilesAmount);

        AudioManager.Instance?.PlaySound(AudioManager.Instance.ammoPickupSound, 1f);

        Debug.Log("Misiles recargados: +" + missilesAmount);
        Destroy(gameObject);
    }
}
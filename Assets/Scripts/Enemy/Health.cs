using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
    }

    void Die()
    {
        // Notifica al GameManager según el tag
        if (CompareTag("Turret"))
            GameManager.Instance?.OnTorretaDestruida();
        else if (CompareTag("Drone"))
            GameManager.Instance?.OnDroneDestruido();
        else if (CompareTag("Boss"))
            GameManager.Instance?.OnBossDestruido();

        // Explosión
        AudioManager.Instance?.PlaySoundAt(
            AudioManager.Instance.explosionSound,
            transform.position, 1f
        );

        // Notifica al HUD
        HUDManager hud = FindFirstObjectByType<HUDManager>();
        if (hud != null)
        {
            if (CompareTag("Turret")) hud.OnTorretaDestruida();
            else if (CompareTag("Drone")) hud.OnDroneDestruido();
        }

        Destroy(gameObject);
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100f;
    float currentHealth;

    [Header("Escudo")]
    public float maxShield = 100f;
    public float shieldRegenRate = 10f;     // Cuánto regenera por segundo
    public float shieldRegenDelay = 3f;     // Segundos sin daño para empezar a regenerar
    float currentShield;
    float lastHitTime = -1f;

    [Header("Invencibilidad")]
    public float invincibilityTime = 0.5f;

    void Start()
    {
        currentHealth = maxHealth;
        currentShield = maxShield;
    }

    void Update()
    {
        RegenerateShield();
    }

    void RegenerateShield()
    {
        // Solo regenera si pasaron X segundos desde el último daño
        if (Time.time - lastHitTime < shieldRegenDelay) return;
        if (currentShield >= maxShield) return;

        currentShield = Mathf.MoveTowards(currentShield, maxShield, shieldRegenRate * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        if (Time.time - lastHitTime < invincibilityTime) return;
        lastHitTime = Time.time;

        // Primero absorbe el escudo
        if (currentShield > 0f)
        {
            float shieldDamage = Mathf.Min(amount, currentShield);
            currentShield -= shieldDamage;
            amount -= shieldDamage;
        }

        // El resto va a la vida
        if (amount > 0f)
        {
            currentHealth -= amount;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        }

        Debug.Log($"Escudo: {currentShield} | Vida: {currentHealth}");

        if (currentHealth <= 0f)
            GameManager.Instance.GameOver();
    }

    // Getters para el HUD
    public float GetHealthPercent() => currentHealth / maxHealth;
    public float GetShieldPercent() => currentShield / maxShield;
    public float GetCurrentHealth() => currentHealth;
    public float GetCurrentShield() => currentShield;
}
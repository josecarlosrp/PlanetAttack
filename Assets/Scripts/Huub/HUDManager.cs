using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Barras")]
    public Image shieldFill;
    public Image healthFill;

    [Header("Misiles")]
    public TextMeshProUGUI missilesText;

    [Header("Objetivos")]
    public TextMeshProUGUI torretasText;
    public TextMeshProUGUI dronesText;

    [Header("Referencias")]
    public PlayerHealth playerHealth;
    public ShipShooter shipShooter;

    [Header("Objetivos totales")]
    public int totalTorretas = 2;
    public int totalDrones = 2;

    int torretasDestruidas = 0;
    int dronesDestruidos = 0;

    void Update()
    {
        UpdateBars();
        UpdateMissiles();
        UpdateObjectives();
    }

    void UpdateBars()
    {
        if (playerHealth == null) return;

        // Escudo Y vida
        shieldFill.fillAmount = playerHealth.GetShieldPercent();
        healthFill.fillAmount = playerHealth.GetHealthPercent();

        // Cambia color de vida según cantidad
        healthFill.color = Color.Lerp(Color.red, Color.green, playerHealth.GetHealthPercent());
    }

    void UpdateMissiles()
    {
        if (shipShooter == null) return;
        missilesText.text = $"{shipShooter.GetCurrentMissiles()} / {shipShooter.GetMaxMissiles()}";
    }

    void UpdateObjectives()
    {
        int torretasRestantes = totalTorretas - torretasDestruidas;
        int dronesRestantes = totalDrones - dronesDestruidos;

        torretasText.text = torretasRestantes > 0
            ? $"Destruye las Torretas: {torretasRestantes} restantes"
            : "Torretas: completado";

        dronesText.text = dronesRestantes > 0
            ? $"Destruye los Drones: {dronesRestantes} restantes"
            : "Drones: completado";
    }

    // Llamar desde Health.cs cuando muere un enemigo
    public void OnTorretaDestruida() => torretasDestruidas++;
    public void OnDroneDestruido() => dronesDestruidos++;
}
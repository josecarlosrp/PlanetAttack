using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Objetivos")]
    public int totalTorretas = 7;
    public int totalDrones = 2;
    public bool necesitaBoss = false;   // El B2 es opcional

    [Header("Estado")]
    bool gameOver = false;
    bool gameWon = false;

    int torretasDestruidas = 0;
    int dronesDestruidos = 0;
    bool bossDestruido = false;
    float startTime;
    int score = 0;

    // Puntos por enemigo
    const int PUNTOS_TORRETA = 100;
    const int PUNTOS_DRONE = 200;
    const int PUNTOS_BOSS = 500;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        startTime = Time.time;
        Time.timeScale = 1f;
    }

    // ── Registro de muertes ──────────────────────────────────

    public void OnTorretaDestruida()
    {
        torretasDestruidas++;
        score += PUNTOS_TORRETA;
        Debug.Log($"Torretas: {torretasDestruidas}/{totalTorretas}");
        CheckVictory();
    }

    public void OnDroneDestruido()
    {
        dronesDestruidos++;
        score += PUNTOS_DRONE;
        Debug.Log($"Drones: {dronesDestruidos}/{totalDrones}");
        CheckVictory();
    }

    public void OnBossDestruido()
    {
        bossDestruido = true;
        score += PUNTOS_BOSS;
        Debug.Log("B2 destruido!");

        if (necesitaBoss) CheckVictory();
    }

    void CheckVictory()
    {
        bool torretasListas = torretasDestruidas >= totalTorretas;
        bool dronesListos = dronesDestruidos >= totalDrones;
        bool bossListo = !necesitaBoss || bossDestruido;

        if (torretasListas && dronesListos && bossListo)
            Victory();
    }

    // ── Game Over y Victoria ─────────────────────────────────

    public void GameOver()
    {
        if (gameOver || gameWon) return;
        gameOver = true;

        float tiempo = Time.time - startTime;
        UIManager.Instance.ShowGameOver(score, tiempo);
        Time.timeScale = 0f;
    }

    void Victory()
    {
        if (gameOver || gameWon) return;
        gameWon = true;

        // Bonus por tiempo — más rápido más puntos
        float tiempo = Time.time - startTime;
        int timeBonus = Mathf.Max(0, 1000 - (int)tiempo * 2);
        score += timeBonus;

        UIManager.Instance.ShowVictory(score, tiempo);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Getters para el HUD
    public int GetScore() => score;
    public int GetTorretasDestruidas() => torretasDestruidas;
    public int GetDronesDestruidos() => dronesDestruidos;
    public bool GetBossDestruido() => bossDestruido;
}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panel Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI gameOverTimeText;
    public Button restartButtonGameOver;
    public Button menuButtonGameOver;

    [Header("Panel Victoria")]
    public GameObject victoryPanel;
    public TextMeshProUGUI victoryScoreText;
    public TextMeshProUGUI victoryTimeText;
    public Button restartButtonVictory;
    public Button menuButtonVictory;

    [Header("Escenas")]
    public string menuSceneName = "MenuPrincipal";

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
    }

    void Start()
    {
        // Bloquea el cursor al inicio del juego
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Botones Game Over
        restartButtonGameOver.onClick.AddListener(GameManager.Instance.RestartGame);
        menuButtonGameOver.onClick.AddListener(GoToMenu);

        // Botones Victoria
        restartButtonVictory.onClick.AddListener(GameManager.Instance.RestartGame);
        menuButtonVictory.onClick.AddListener(GoToMenu);
    }

    public void ShowGameOver(int score, float tiempo)
    {
        gameOverPanel.SetActive(true);
        gameOverScoreText.text = $"Puntuación: {score}";
        gameOverTimeText.text = $"Tiempo: {FormatTime(tiempo)}";

        // Desbloquea el cursor para poder clickear botones
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowVictory(int score, float tiempo)
    {
        victoryPanel.SetActive(true);
        victoryScoreText.text = $"Puntuación: {score}";
        victoryTimeText.text = $"Tiempo: {FormatTime(tiempo)}";

        // Desbloquea el cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void GoToMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(menuSceneName);
    }

    string FormatTime(float seconds)
    {
        int mins = (int)(seconds / 60);
        int secs = (int)(seconds % 60);
        return $"{mins:00}:{secs:00}";
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public TMP_Text liveScoreText;
    public TMP_Text finalScoreText;
    public TMP_Text startText;

    int score = 0;
    bool isGameOver = false;

    public bool IsStarted { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        IsStarted = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (startText != null)
            startText.gameObject.SetActive(true);

        UpdateScoreUI();
    }

    public void StartGame()
    {
        if (IsStarted || isGameOver) return;

        IsStarted = true;

        if (startText != null)
            startText.gameObject.SetActive(false);

        // Start background music only when gameplay begins
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateScoreUI();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayScore();
    }

    void UpdateScoreUI()
    {
        if (liveScoreText != null)
            liveScoreText.text = score.ToString();

        if (finalScoreText != null)
            finalScoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Stop background music
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopMusic();

        // Play Game Over sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();

        UpdateScoreUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

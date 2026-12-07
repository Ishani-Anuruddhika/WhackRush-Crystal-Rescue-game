
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gameplayPanel;
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    [Header("Gameplay Text")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI livesText;

    [Header("Final Score")]
    public TextMeshProUGUI victoryScoreText;
    public TextMeshProUGUI gameOverScoreText;

    [Header("Buttons")]
    public Button playButton;
    public Button[] restartButtons;

    private void Start()
    {
        ShowStartScreen();

        if (playButton != null)
        {
            playButton.onClick.AddListener(StartGame);
        }
        else
        {
            Debug.LogError("Play Button is not assigned!");
        }

        foreach (Button button in restartButtons)
        {
            if (button != null)
            {
                button.onClick.AddListener(StartGame);
            }
        }
    }

    public void ShowStartScreen()
    {
        startPanel.SetActive(true);
        gameplayPanel.SetActive(false);
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        gameplayPanel.SetActive(true);
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        GameManager.Instance.StartGame();
    }

    public void UpdateHUD(int score, int lives, float timeRemaining)
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score.ToString("000");
        }

        if (timerText != null)
        {
            timerText.text = "TIME: " + Mathf.CeilToInt(timeRemaining);
        }

        if (livesText != null)
        {
            livesText.text = "LIVES: " +
                new string('♥', Mathf.Max(0, lives));
        }
    }

    public void ShowEndScreen(bool victory, int finalScore)
    {
        gameplayPanel.SetActive(false);

        if (victory)
        {
            victoryPanel.SetActive(true);

            if (victoryScoreText != null)
            {
                victoryScoreText.text = "FINAL SCORE: " + finalScore;
            }
        }
        else
        {
            gameOverPanel.SetActive(true);

            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = "FINAL SCORE: " + finalScore;
            }
        }
    }
}

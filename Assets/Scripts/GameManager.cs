
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int startingLives = 3;
    public int targetScore = 100;
    public float gameDuration = 30f;

    [Header("Game Data")]
    public int score;
    public int lives;
    public float timeRemaining;

    public bool isPlaying;
    public bool isGameOver;
    public bool hasWon;

    [Header("References")]
    public TargetSpawner targetSpawner;
    public UIManager uiManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        isPlaying = false;
        isGameOver = false;
        hasWon = false;

        score = 0;
        lives = startingLives;
        timeRemaining = gameDuration;

        if (uiManager != null)
        {
            uiManager.ShowStartScreen();
        }
        else
        {
            Debug.LogError("UIManager is not assigned!");
        }
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        HandleMouseInput();
        UpdateTimer();
    }

    public void StartGame()
    {
        score = 0;
        lives = startingLives;
        timeRemaining = gameDuration;

        isPlaying = true;
        isGameOver = false;
        hasWon = false;

        Debug.Log("GAME STARTED!");

        if (uiManager != null)
        {
            uiManager.UpdateHUD(score, lives, timeRemaining);
        }

        if (targetSpawner != null)
        {
            targetSpawner.StartSpawning();
        }
        else
        {
            Debug.LogError("TargetSpawner is not assigned!");
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogError("Main Camera is missing!");
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                CrystalTarget target =
                    hit.collider.GetComponentInParent<CrystalTarget>();

                if (target != null)
                {
                    target.Hit();
                }
            }
        }
    }

    private void UpdateTimer()
    {
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame(false);
        }

        if (uiManager != null)
        {
            uiManager.UpdateHUD(score, lives, timeRemaining);
        }
    }

    public void AddScore(int amount)
    {
        if (!isPlaying)
            return;

        score += amount;

        if (score >= targetScore)
        {
            score = targetScore;
            EndGame(true);
        }

        if (uiManager != null)
        {
            uiManager.UpdateHUD(score, lives, timeRemaining);
        }

        Debug.Log("SCORE: " + score);
    }

    public void LoseLife()
    {
        if (!isPlaying)
            return;

        lives--;

        if (lives < 0)
            lives = 0;

        if (uiManager != null)
        {
            uiManager.UpdateHUD(score, lives, timeRemaining);
        }

        Debug.Log("LIVES REMAINING: " + lives);

        if (lives <= 0)
        {
            EndGame(false);
        }
    }

    public void EndGame(bool victory)
    {
        if (!isPlaying)
            return;

        isPlaying = false;
        isGameOver = true;
        hasWon = victory;

        Debug.Log(victory ? "YOU WIN!" : "GAME OVER!");

        if (targetSpawner != null)
        {
            targetSpawner.StopSpawning();
        }

        if (uiManager != null)
        {
            uiManager.ShowEndScreen(victory, score);
        }
    }
}

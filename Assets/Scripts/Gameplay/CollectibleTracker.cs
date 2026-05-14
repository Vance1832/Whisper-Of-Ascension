using UnityEngine;
using TMPro;

public class CollectibleTracker : MonoBehaviour
{
    [Header("Collectibles")]
    public int totalToCollect = 5;
    public TextMeshProUGUI counterText;
    public bool enableCounterText = true;

    [Header("Timer")]
    public float timeLimitSeconds = 120f;
    public TextMeshProUGUI timerText;
    public bool enableTimer = false;

    [Header("Win/Lose UI")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameUIManager uiManager;
    public float endDelaySeconds = 0.5f;
    public bool autoWinOnCollect = false;

    [Header("Optional")]
    public GhostController playerController;
    public bool stopTimeOnEnd = true;

    private int current;
    private float timeLeft;
    private bool gameEnded;
    private bool endScheduled;
    public bool IsComplete => current >= totalToCollect;
    public int TotalCollected => current;
    public event System.Action OnAllCollected;
    private bool stageComplete;

    public void ResetCount()
    {
        current = 0;
        stageComplete = false;
        UpdateUI();
    }

    private void Start()
    {
        timeLeft = timeLimitSeconds;
        UpdateUI();

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    private void Update()
    {
        if (gameEnded) return;

        if (enableTimer)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                LoseGame();
            }

            UpdateTimerUI();
        }
    }

    public void Add(int amount)
    {
        if (gameEnded) return;

        current += amount;
        UpdateUI();

        if (current >= totalToCollect)
        {
            if (!stageComplete)
            {
                stageComplete = true;
                OnAllCollected?.Invoke();
            }
            if (autoWinOnCollect)
            {
                WinGame();
            }
        }
    }

    private void WinGame()
    {
        gameEnded = true;
        if (!endScheduled)
        {
            endScheduled = true;
            StartCoroutine(EndAfterDelay(true));
        }
    }

    private void LoseGame()
    {
        gameEnded = true;
        if (!endScheduled)
        {
            endScheduled = true;
            StartCoroutine(EndAfterDelay(false));
        }
    }

    private System.Collections.IEnumerator EndAfterDelay(bool win)
    {
        if (endDelaySeconds > 0f)
        {
            yield return new WaitForSeconds(endDelaySeconds);
        }

        if (uiManager != null)
        {
            if (win) uiManager.ShowWin();
            else uiManager.ShowLose();
        }
        else
        {
            if (win && winPanel != null) winPanel.SetActive(true);
            if (!win && losePanel != null) losePanel.SetActive(true);
            EndGame();
        }
    }

    private void EndGame()
    {
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        if (stopTimeOnEnd)
        {
            Time.timeScale = 0f;
        }
    }

    private void UpdateUI()
    {
        if (enableCounterText && counterText != null)
        {
            int left = Mathf.Max(0, totalToCollect - current);
            counterText.text = "Relics Left: " + left;
        }
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (enableTimer && timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeLeft);
            int minutes = seconds / 60;
            int rem = seconds % 60;
            timerText.text = $"Time: {minutes:00}:{rem:00}";
        }
    }
}

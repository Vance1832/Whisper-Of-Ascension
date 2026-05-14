using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject pauseButton;
    public AudioSource musicSource;
    public StoryUI storyUI;

    [Header("Scenes")]
    public string mainMenuSceneName = ""; // optional


    private void Start()
    {
        if (storyUI == null)
        {
            storyUI = FindFirstObjectByType<StoryUI>();
        }
        SetPanelActive(pausePanel, false);
        SetPanelActive(winPanel, false);
        SetPanelActive(losePanel, false);
        SetPanelActive(pauseButton, true);
        Time.timeScale = 1f;
    }

    // Pause is driven by UI buttons (no legacy Input polling).

    public void PauseGame()
    {
        SetPanelActive(pausePanel, true);
        SetPanelActive(pauseButton, false);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        SetPanelActive(pausePanel, false);
        SetPanelActive(pauseButton, true);
        Time.timeScale = 1f;
    }

    public void ShowWin()
    {
        SetPanelActive(winPanel, true);
        SetPanelActive(pauseButton, false);
        if (storyUI != null) storyUI.ClearGuide();
        if (musicSource != null) musicSource.Stop();
        Time.timeScale = 0f;
    }

    public void ShowLose()
    {
        SetPanelActive(losePanel, true);
        SetPanelActive(pauseButton, false);
        if (storyUI != null) storyUI.ClearGuide();
        if (musicSource != null) musicSource.Stop();
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        int current = SceneManager.GetActiveScene().buildIndex;
        int next = current + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(next);
        }
        else
        {
            SceneManager.LoadScene(current);
        }
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Application.Quit();
        }
    }

    private void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }
}

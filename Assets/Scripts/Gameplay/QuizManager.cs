using System.Collections.Generic;
using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public CaseManager caseManager;
    public CollectibleTracker tracker;
    public GameUIManager uiManager;
    public StoryUI storyUI;
    public QuizUI quizUI;
    public GhostController playerController;

    public string promptIdentity = "Who were you?";
    public string promptDeath = "How did you die?";
    public string promptAscend = "How will you ascend?";

    [Header("Guide Text")]
    public string guideFindSpirit = "Find the spirit guide.";
    public string guideCollectClues = "Collect the memory shards.";
    public string guideReturnToSpirit = "Return to the spirit guide.";
    public string guideFindNextSpirit = "Find another spirit guide.";

    public int choicesPerQuestion = 3;
    public int collectiblesPerStage = 3;

    public GameObject identityCollectiblesRoot;
    public GameObject deathCollectiblesRoot;
    public GameObject ritualCollectiblesRoot;
    public bool autoStartStage = false;
    public GameObject identityTreeVfx;
    public GameObject deathTreeVfx;
    public GameObject ritualTreeVfx;

    private string[] identityOptions;
    private string[] deathOptions;
    private string[] ritualOptions;

    public CaseManager.CaseStage CurrentStage { get; private set; } = CaseManager.CaseStage.Identity;

    private void Awake()
    {
        if (caseManager == null) caseManager = FindFirstObjectByType<CaseManager>();
        if (tracker == null) tracker = FindFirstObjectByType<CollectibleTracker>();
        if (uiManager == null) uiManager = FindFirstObjectByType<GameUIManager>();
        if (storyUI == null) storyUI = FindFirstObjectByType<StoryUI>();
        if (playerController == null) playerController = FindFirstObjectByType<GhostController>();
    }

    private void Start()
    {
        if (autoStartStage)
        {
            InitializeStage();
        }
        else
        {
            // Start state: Identity stage active, no collectibles, tree light waits for ghost intro to finish.
            CurrentStage = CaseManager.CaseStage.Identity;
            HideAllCollectibles();
            if (storyUI != null && storyUI.IsDialoguePlaying)
            {
                HideAllTreeVfx();
                StartCoroutine(ShowIdentityAfterIntro());
            }
            else
            {
                ShowOnlyTreeVfx(CurrentStage);
            }
            if (storyUI != null) storyUI.ShowGuideWhenIdle(guideFindSpirit);
        }

        if (tracker != null)
        {
            tracker.OnAllCollected += HandleAllCollected;
        }
    }

    public void InitializeStage()
    {
        SetStage(CaseManager.CaseStage.Identity);
    }

    public bool ReadyForQuiz()
    {
        return tracker != null && tracker.TotalCollected >= tracker.totalToCollect;
    }

    public void StartQuiz()
    {
        if (!ReadyForQuiz())
        {
            if (storyUI != null) storyUI.ShowGuideWhenIdle("You need all memory shards first.");
            return;
        }

        if (caseManager == null || quizUI == null)
        {
            return;
        }

        if (playerController != null) playerController.enabled = false;

        identityOptions = BuildOptions(caseManager.pool?.identities, caseManager.CurrentIdentity, choicesPerQuestion);
        deathOptions = BuildOptions(caseManager.pool?.deaths, caseManager.CurrentDeath, choicesPerQuestion);
        ritualOptions = BuildOptions(caseManager.pool?.rituals, caseManager.CurrentRitual, choicesPerQuestion);

        switch (CurrentStage)
        {
            case CaseManager.CaseStage.Identity:
                AskIdentity();
                break;
            case CaseManager.CaseStage.Death:
                AskDeath();
                break;
            case CaseManager.CaseStage.Ritual:
                AskRitual();
                break;
        }
    }

    private void AskIdentity()
    {
        quizUI.Show(promptIdentity, identityOptions, IndexOf(identityOptions, caseManager.CurrentIdentity), OnIdentityAnswered);
    }

    private void OnIdentityAnswered(bool correct)
    {
        if (!correct)
        {
            Fail();
            return;
        }

        AdvanceStage(CaseManager.CaseStage.Death, guideFindNextSpirit);
    }

    private void AskDeath()
    {
        quizUI.Show(promptDeath, deathOptions, IndexOf(deathOptions, caseManager.CurrentDeath), OnDeathAnswered);
    }

    private void OnDeathAnswered(bool correct)
    {
        if (!correct)
        {
            Fail();
            return;
        }

        AdvanceStage(CaseManager.CaseStage.Ritual, guideFindNextSpirit);
    }

    private void AskRitual()
    {
        quizUI.Show(promptAscend, ritualOptions, IndexOf(ritualOptions, caseManager.CurrentRitual), OnRitualAnswered);
    }

    private void OnRitualAnswered(bool correct)
    {
        if (!correct)
        {
            Fail();
            return;
        }

        Win();
    }

    private void Win()
    {
        if (playerController != null) playerController.enabled = true;
        if (uiManager != null) uiManager.ShowWin();
    }

    private void Fail()
    {
        if (playerController != null) playerController.enabled = true;
        if (uiManager != null) uiManager.ShowLose();
    }

    private void AdvanceStage(CaseManager.CaseStage nextStage, string message)
    {
        SetStage(nextStage);
        if (storyUI != null && !string.IsNullOrWhiteSpace(message))
        {
            storyUI.ShowGuideWhenIdle(message);
        }
        if (playerController != null) playerController.enabled = true;
    }

    private void SetStage(CaseManager.CaseStage stage)
    {
        CurrentStage = stage;

        if (tracker != null)
        {
            tracker.ResetCount();
        }

        HideAllCollectibles();
        // After a correct quiz, guide player to the next tree (no collectibles yet).
        ShowOnlyTreeVfx(stage);
    }

    private void HandleAllCollected()
    {
        // When stage is complete, show only the current stage tree VFX to guide player back.
        ShowOnlyTreeVfx(CurrentStage);
        if (storyUI != null) storyUI.ShowGuideWhenIdle(guideReturnToSpirit);
    }

    public void EnableCollectiblesForStage(CaseManager.CaseStage stage)
    {
        if (tracker != null)
        {
            tracker.totalToCollect = collectiblesPerStage;
            tracker.ResetCount();
        }

        HideAllCollectibles();

        if (identityCollectiblesRoot != null) identityCollectiblesRoot.SetActive(stage == CaseManager.CaseStage.Identity);
        if (deathCollectiblesRoot != null) deathCollectiblesRoot.SetActive(stage == CaseManager.CaseStage.Death);
        if (ritualCollectiblesRoot != null) ritualCollectiblesRoot.SetActive(stage == CaseManager.CaseStage.Ritual);

        // Hide tree VFX while collecting.
        if (identityTreeVfx != null) identityTreeVfx.SetActive(false);
        if (deathTreeVfx != null) deathTreeVfx.SetActive(false);
        if (ritualTreeVfx != null) ritualTreeVfx.SetActive(false);

        if (storyUI != null)
        {
            storyUI.ShowGuideWhenIdle(guideCollectClues);
        }
    }

    private void HideAllCollectibles()
    {
        if (identityCollectiblesRoot != null) identityCollectiblesRoot.SetActive(false);
        if (deathCollectiblesRoot != null) deathCollectiblesRoot.SetActive(false);
        if (ritualCollectiblesRoot != null) ritualCollectiblesRoot.SetActive(false);
    }

    private void ShowOnlyTreeVfx(CaseManager.CaseStage stage)
    {
        if (identityTreeVfx != null) identityTreeVfx.SetActive(stage == CaseManager.CaseStage.Identity);
        if (deathTreeVfx != null) deathTreeVfx.SetActive(stage == CaseManager.CaseStage.Death);
        if (ritualTreeVfx != null) ritualTreeVfx.SetActive(stage == CaseManager.CaseStage.Ritual);
    }

    private void HideAllTreeVfx()
    {
        if (identityTreeVfx != null) identityTreeVfx.SetActive(false);
        if (deathTreeVfx != null) deathTreeVfx.SetActive(false);
        if (ritualTreeVfx != null) ritualTreeVfx.SetActive(false);
    }

    private System.Collections.IEnumerator ShowIdentityAfterIntro()
    {
        // Wait until StoryUI reports intro complete
        while (storyUI != null && storyUI.IsDialoguePlaying)
        {
            yield return null;
        }
        ShowOnlyTreeVfx(CurrentStage);
    }

    private static int IndexOf(string[] array, string value)
    {
        if (array == null) return -1;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == value) return i;
        }
        return -1;
    }

    private static string[] BuildOptions<T>(List<T> pool, string correct, int count) where T : class
    {
        if (pool == null || pool.Count == 0)
        {
            return new[] { correct };
        }

        List<string> options = new List<string>();
        options.Add(correct);

        int safety = 0;
        while (options.Count < count && safety < 50)
        {
            int idx = Random.Range(0, pool.Count);
            string name = GetName(pool[idx]);
            if (!string.IsNullOrWhiteSpace(name) && !options.Contains(name))
            {
                options.Add(name);
            }
            safety++;
        }

        for (int i = options.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            string temp = options[i];
            options[i] = options[j];
            options[j] = temp;
        }

        return options.ToArray();
    }

    private static string GetName<T>(T item) where T : class
    {
        switch (item)
        {
            case IdentityOption id:
                return id.name;
            case DeathOption d:
                return d.name;
            case RitualOption r:
                return r.name;
            default:
                return string.Empty;
        }
    }
}

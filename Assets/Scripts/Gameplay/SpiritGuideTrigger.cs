using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SpiritGuideTrigger : MonoBehaviour
{
    [TextArea(2, 4)] public string[] guideDialogue;
    public float lineSeconds = 3.5f;
    public float startDelaySeconds = 1f;
    public StoryUI storyUI;
    public GameObject collectiblesRoot;
    public GameObject guideVfxObject;
    public bool hideGuideVfxOnTrigger = true;
    public bool triggerOnce = true;
    public bool disablePlayerDuringDialogue = true;
    public GhostController playerController;
    public QuizManager quizManager;
    public CaseManager.CaseStage requiredStage = CaseManager.CaseStage.Identity;
    public bool useAsIntroGuide = true;

    private bool hasTriggered;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (quizManager == null)
        {
            quizManager = FindFirstObjectByType<QuizManager>();
        }

        if (quizManager != null && quizManager.CurrentStage != requiredStage)
        {
            return;
        }

        if (triggerOnce && hasTriggered)
        {
            // If already triggered, use this as the quiz start point
            if (quizManager != null)
            {
                quizManager.StartQuiz();
            }
            return;
        }

        hasTriggered = true;

        if (useAsIntroGuide && disablePlayerDuringDialogue)
        {
            if (playerController == null)
            {
                playerController = FindFirstObjectByType<GhostController>();
            }

            if (playerController != null)
            {
                playerController.enabled = false;
            }
        }

        if (hideGuideVfxOnTrigger && guideVfxObject != null)
        {
            guideVfxObject.SetActive(false);
        }

        if (storyUI == null)
        {
            storyUI = FindFirstObjectByType<StoryUI>();
        }

        if (storyUI != null)
        {
            storyUI.ClearGuide();
        }

        if (useAsIntroGuide && storyUI != null)
        {
            StartCoroutine(PlayAfterDelay());
        }
        else
        {
            // For non-intro guides, go straight to quiz
            if (quizManager != null)
            {
                quizManager.StartQuiz();
            }
        }
    }

    private void ActivateCollectibles()
    {
        if (quizManager != null)
        {
            quizManager.EnableCollectiblesForStage(requiredStage);
        }
        else if (collectiblesRoot != null)
        {
            collectiblesRoot.SetActive(true);
        }

        if (useAsIntroGuide && disablePlayerDuringDialogue && playerController != null)
        {
            playerController.enabled = true;
        }
    }

    private System.Collections.IEnumerator PlayAfterDelay()
    {
        if (startDelaySeconds > 0f)
        {
            yield return new WaitForSeconds(startDelaySeconds);
        }

        // Use TreeText if available, otherwise StoryText
        if (storyUI.treeText != null)
        {
            storyUI.PlayDialogueOn(storyUI.treeText, guideDialogue, lineSeconds, ActivateCollectibles, 0f);
        }
        else
        {
            storyUI.PlayDialogue(guideDialogue, lineSeconds, ActivateCollectibles);
        }
    }
}

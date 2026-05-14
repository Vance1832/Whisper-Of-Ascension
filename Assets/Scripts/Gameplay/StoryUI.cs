using System.Collections;
using TMPro;
using UnityEngine;

public class StoryUI : MonoBehaviour
{
    public TextMeshProUGUI ghostText;
    public TextMeshProUGUI treeText;
    public TextMeshProUGUI hintText;
    public TextMeshProUGUI guideText;
    public float displaySeconds = 4f;
    [TextArea(2, 4)] public string startMessage = "";
    [TextArea(2, 4)] public string[] startDialogue;
    public float startLineSeconds = 3.5f;
    public float startDelaySeconds = 2f;
    public bool playStartOnAwake = true;
    public bool typeGhostText = true;
    public float ghostCharsPerSecond = 35f;
    public float onStartDialogueCompleteDelay = 1f;

    private Coroutine dialogueRoutine;
    private Coroutine clearGhostRoutine;
    private Coroutine clearTreeRoutine;
    private Coroutine clearHintRoutine;
    private Coroutine clearGuideRoutine;
    private bool isDialoguePlaying;
    private string pendingGuideText;
    private bool hasPendingGuide;
    private Coroutine ghostTypeRoutine;
    private bool startDialogueCompleted;

    public bool IsDialoguePlaying => isDialoguePlaying;
    public bool StartDialogueCompleted => startDialogueCompleted;

    private void Awake()
    {
        // If we plan to play a start dialogue/message, block guide text immediately.
        if (playStartOnAwake && ((startDialogue != null && startDialogue.Length > 0) || !string.IsNullOrWhiteSpace(startMessage)))
        {
            isDialoguePlaying = true;
        }
    }

    private void Start()
    {
        if (!playStartOnAwake)
        {
            return;
        }

        if (startDialogue != null && startDialogue.Length > 0)
        {
            TextMeshProUGUI target = ghostText != null ? ghostText : guideText;
            ClearGuide();
            dialogueRoutine = StartCoroutine(PlayDialogueRoutine(startDialogue, startLineSeconds, null, startDelaySeconds, target));
            return;
        }

        if (!string.IsNullOrWhiteSpace(startMessage))
        {
            TextMeshProUGUI target = ghostText != null ? ghostText : guideText;
            ClearGuide();
            dialogueRoutine = StartCoroutine(PlayDialogueRoutine(new[] { startMessage }, startLineSeconds, null, startDelaySeconds, target));
        }
    }

    public void Show(string text)
    {
        // Default: route to Guide text if available, else Ghost.
        if (guideText != null)
        {
            ShowGuide(text);
            return;
        }
        ShowGhost(text);
    }

    public void ShowGhost(string text, float? seconds = null)
    {
        if (ghostText == null)
        {
            return;
        }

        if (!typeGhostText)
        {
            ShowOn(ghostText, text, seconds);
            return;
        }

        if (ghostTypeRoutine != null)
        {
            StopCoroutine(ghostTypeRoutine);
        }

        ghostTypeRoutine = StartCoroutine(TypeTextRoutine(ghostText, text, ghostCharsPerSecond, seconds));
    }

    public void ShowTree(string text, float? seconds = null)
    {
        ShowOn(treeText, text, seconds);
    }

    public void ShowHint(string text, float? seconds = null)
    {
        ShowOn(hintText, text, seconds);
    }

    public void ShowGuide(string text, float? seconds = null)
    {
        ShowOn(guideText, text, seconds);
    }

    public void ShowGuidePersistent(string text)
    {
        ShowOn(guideText, text, 0f);
    }

    public void ShowGuideWhenIdle(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        if (isDialoguePlaying)
        {
            pendingGuideText = text;
            hasPendingGuide = true;
            return;
        }

        ShowGuidePersistent(text);
    }

    public void ClearGuide()
    {
        if (guideText != null)
        {
            guideText.text = string.Empty;
        }
    }

    private void ShowOn(TextMeshProUGUI target, string text, float? seconds)
    {
        if (target == null)
        {
            return;
        }

        target.text = text;

        float s = seconds ?? displaySeconds;
        if (s > 0f)
        {
            StartClearForTarget(target, s);
        }
    }

    private IEnumerator ClearSpecificAfterDelay(TextMeshProUGUI target, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (target != null)
        {
            target.text = string.Empty;
        }
    }

    private void StartClearForTarget(TextMeshProUGUI target, float seconds)
    {
        if (target == null)
        {
            return;
        }

        if (target == ghostText && clearGhostRoutine != null)
        {
            StopCoroutine(clearGhostRoutine);
        }
        if (target == treeText && clearTreeRoutine != null)
        {
            StopCoroutine(clearTreeRoutine);
        }
        if (target == hintText && clearHintRoutine != null)
        {
            StopCoroutine(clearHintRoutine);
        }
        if (target == guideText && clearGuideRoutine != null)
        {
            StopCoroutine(clearGuideRoutine);
        }

        Coroutine routine = StartCoroutine(ClearSpecificAfterDelay(target, seconds));
        if (target == ghostText)
        {
            clearGhostRoutine = routine;
        }
        else if (target == treeText)
        {
            clearTreeRoutine = routine;
        }
        else if (target == hintText)
        {
            clearHintRoutine = routine;
        }
        else if (target == guideText)
        {
            clearGuideRoutine = routine;
        }
    }

    public void PlayDialogue(string[] lines, float lineSeconds, System.Action onComplete)
    {
        if (lines == null || lines.Length == 0)
        {
            onComplete?.Invoke();
            return;
        }

        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
        }

        TextMeshProUGUI target = ghostText != null ? ghostText : guideText;
        dialogueRoutine = StartCoroutine(PlayDialogueRoutine(lines, lineSeconds, onComplete, 0f, target));
    }

    public void PlayDialogueOn(TextMeshProUGUI target, string[] lines, float lineSeconds, System.Action onComplete, float initialDelay = 0f)
    {
        if (lines == null || lines.Length == 0)
        {
            onComplete?.Invoke();
            return;
        }

        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
        }

        dialogueRoutine = StartCoroutine(PlayDialogueRoutine(lines, lineSeconds, onComplete, initialDelay, target));
    }

    private IEnumerator PlayDialogueRoutine(string[] lines, float lineSeconds, System.Action onComplete, float initialDelay, TextMeshProUGUI target)
    {
        if (initialDelay > 0f)
        {
            yield return new WaitForSeconds(initialDelay);
        }

        isDialoguePlaying = true;

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                if (target != null)
                {
                    if (typeGhostText && target == ghostText)
                    {
                        if (ghostTypeRoutine != null)
                        {
                            StopCoroutine(ghostTypeRoutine);
                        }
                        ghostTypeRoutine = StartCoroutine(TypeTextRoutine(ghostText, line, ghostCharsPerSecond, null));
                        float typedDuration = ghostCharsPerSecond > 0f ? (line.Length / ghostCharsPerSecond) : lineSeconds;
                        float waitTime = Mathf.Max(lineSeconds, typedDuration);
                        yield return new WaitForSeconds(waitTime);
                        continue;
                    }
                    else
                    {
                        target.text = line;
                    }
                }
                else
                {
                    Show(line);
                }
                yield return new WaitForSeconds(lineSeconds);
            }
        }

        if (target != null)
        {
            if (target == ghostText && ghostTypeRoutine != null)
            {
                StopCoroutine(ghostTypeRoutine);
                ghostTypeRoutine = null;
            }
            target.text = string.Empty;
        }

        isDialoguePlaying = false;
        if (hasPendingGuide)
        {
            ShowGuidePersistent(pendingGuideText);
            hasPendingGuide = false;
            pendingGuideText = string.Empty;
        }

        if (!startDialogueCompleted)
        {
            startDialogueCompleted = true;
        }

        if (onStartDialogueCompleteDelay > 0f)
        {
            yield return new WaitForSeconds(onStartDialogueCompleteDelay);
        }

        onComplete?.Invoke();
    }

    private IEnumerator TypeTextRoutine(TextMeshProUGUI target, string fullText, float charsPerSecond, float? clearAfterSeconds)
    {
        if (target == null)
        {
            yield break;
        }

        target.text = string.Empty;

        if (string.IsNullOrEmpty(fullText))
        {
            yield break;
        }

        float delay = charsPerSecond > 0f ? 1f / charsPerSecond : 0f;
        for (int i = 0; i < fullText.Length; i++)
        {
            target.text += fullText[i];
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }
        }

        if (clearAfterSeconds.HasValue && clearAfterSeconds.Value > 0f)
        {
            yield return new WaitForSeconds(clearAfterSeconds.Value);
            if (target != null)
            {
                target.text = string.Empty;
            }
        }
    }
}

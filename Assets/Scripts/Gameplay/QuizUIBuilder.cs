using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizUIBuilder : MonoBehaviour
{
    public Canvas targetCanvas;
    public bool buildOnStart = false;
    public bool replaceExisting = false;

    public void Build()
    {
        if (targetCanvas == null)
        {
            targetCanvas = FindFirstObjectByType<Canvas>();
            if (targetCanvas == null) return;
        }

        Transform existing = targetCanvas.transform.Find("QuizPanel");
        if (existing != null)
        {
            if (replaceExisting)
            {
                DestroyImmediate(existing.gameObject);
            }
            else
            {
                return;
            }
        }

        GameObject panel = CreateUIObject("QuizPanel", targetCanvas.transform);
        RectTransform panelRt = panel.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(600, 320);
        panelRt.anchoredPosition = Vector2.zero;
        Image panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.65f);

        GameObject qText = CreateUIObject("QuestionText", panel.transform);
        RectTransform qRt = qText.AddComponent<RectTransform>();
        qRt.anchorMin = new Vector2(0.5f, 1f);
        qRt.anchorMax = new Vector2(0.5f, 1f);
        qRt.sizeDelta = new Vector2(560, 80);
        qRt.anchoredPosition = new Vector2(0, -30);
        var qTmp = qText.AddComponent<TextMeshProUGUI>();
        qTmp.text = "Question";
        qTmp.fontSize = 28;
        qTmp.alignment = TextAlignmentOptions.Center;

        Button[] buttons = new Button[3];
        TextMeshProUGUI[] labels = new TextMeshProUGUI[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject btnObj = CreateUIObject($"AnswerButton{i + 1}", panel.transform);
            RectTransform bRt = btnObj.AddComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 0.5f);
            bRt.anchorMax = new Vector2(0.5f, 0.5f);
            bRt.sizeDelta = new Vector2(520, 50);
            bRt.anchoredPosition = new Vector2(0, 60 - (i * 70));

            Image bImg = btnObj.AddComponent<Image>();
            bImg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

            Button btn = btnObj.AddComponent<Button>();
            buttons[i] = btn;

            GameObject labelObj = CreateUIObject("Text", btnObj.transform);
            RectTransform lRt = labelObj.AddComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0.5f, 0.5f);
            lRt.anchorMax = new Vector2(0.5f, 0.5f);
            lRt.sizeDelta = new Vector2(500, 40);
            lRt.anchoredPosition = Vector2.zero;
            var lTmp = labelObj.AddComponent<TextMeshProUGUI>();
            lTmp.text = $"Option {i + 1}";
            lTmp.fontSize = 22;
            lTmp.alignment = TextAlignmentOptions.Center;
            labels[i] = lTmp;
        }

        panel.SetActive(false);

        QuizUI quizUI = FindFirstObjectByType<QuizUI>();
        if (quizUI == null)
        {
            GameObject quizObj = CreateUIObject("QuizUI", targetCanvas.transform);
            quizUI = quizObj.AddComponent<QuizUI>();
        }

        quizUI.panel = panel;
        quizUI.questionText = qTmp;
        quizUI.answerButtons = buttons;
        quizUI.answerLabels = labels;

        QuizManager quizManager = FindFirstObjectByType<QuizManager>();
        if (quizManager != null)
        {
            quizManager.quizUI = quizUI;
        }
    }

    [ContextMenu("Build Quiz UI")]
    private void BuildFromMenu()
    {
        Build();
    }

    [ContextMenu("Build Quiz UI (Replace)")]
    private void BuildFromMenuReplace()
    {
        replaceExisting = true;
        Build();
        replaceExisting = false;
    }

    private void Start()
    {
        if (buildOnStart)
        {
            Build();
        }
    }

    private GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }
}

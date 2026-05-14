using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI[] answerLabels;

    private int correctIndex = -1;
    private Action<bool> onComplete;

    public void Show(string question, string[] options, int correct, Action<bool> complete)
    {
        if (panel != null) panel.SetActive(true);
        if (questionText != null) questionText.text = question;

        correctIndex = correct;
        onComplete = complete;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int idx = i;
            if (answerLabels != null && i < answerLabels.Length)
            {
                answerLabels[i].text = (options != null && i < options.Length) ? options[i] : string.Empty;
            }

            if (answerButtons[i] != null)
            {
                answerButtons[i].gameObject.SetActive(options != null && i < options.Length && !string.IsNullOrWhiteSpace(options[i]));
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => Select(idx));
            }
        }
    }

    private void Select(int index)
    {
        bool correct = index == correctIndex;
        if (panel != null) panel.SetActive(false);
        onComplete?.Invoke(correct);
    }
}

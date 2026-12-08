using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

[System.Serializable]
public class WizardResult
{
    public int score;
    public int total;
    public int[] answers;
    public bool passed;
}

public class Wizard : MonoBehaviour
{
    class Question
    {
        public string text;
        public string[] options;
        public int correct;
    }

    enum Step { Ask, Feedback, Done }

    Question[] questions =
    {
        new Question { text = "Скільки предметів потрібно зібрати?", options = new[] { "2", "3", "4" }, correct = 1 },
        new Question { text = "Що кладемо в зону «Голка»?", options = new[] { "Тканину", "Голку", "Котушку" }, correct = 1 },
        new Question { text = "Чим відкривається ця панель?", options = new[] { "Кнопкою меню", "Тригером", "Грип-кнопкою" }, correct = 0 }
    };

    GameObject root;
    TextMeshProUGUI title, body, feedback, nextLabel;
    Button nextButton;
    Button[] optionButtons = new Button[3];
    TextMeshProUGUI[] optionLabels = new TextMeshProUGUI[3];
    Step step;
    int index;
    int score;
    int[] answers;

    void Start()
    {
        Transform panel = transform.Find("Panel");
        MakeButton(panel, "WizardStart", "Майстер", new Vector2(0, -178), new Vector2(140, 30), out _).onClick.AddListener(Begin);
        BuildWizard();
        root.SetActive(false);
    }

    void BuildWizard()
    {
        root = new GameObject("WizardPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        root.transform.SetParent(transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.14f, 1f);

        title = MakeText(root.transform, "Title", new Vector2(0, 150), new Vector2(560, 40), 30, Color.white);
        body = MakeText(root.transform, "Body", new Vector2(0, 85), new Vector2(560, 60), 26, Color.white);
        feedback = MakeText(root.transform, "Feedback", new Vector2(0, -105), new Vector2(560, 40), 24, Color.white);

        for (int i = 0; i < 3; i++)
        {
            int n = i;
            optionButtons[i] = MakeButton(root.transform, "Option" + i, "", new Vector2(0, 20 - i * 55), new Vector2(420, 45), out optionLabels[i]);
            optionButtons[i].onClick.AddListener(() => Choose(n));
        }

        nextButton = MakeButton(root.transform, "Next", "Далі", new Vector2(0, -160), new Vector2(200, 45), out nextLabel);
        nextButton.onClick.AddListener(Next);
    }

    void Begin()
    {
        index = 0;
        score = 0;
        answers = new int[questions.Length];
        root.SetActive(true);
        ShowQuestion();
    }

    void ShowQuestion()
    {
        step = Step.Ask;
        title.text = "Питання " + (index + 1) + " з " + questions.Length;
        body.text = questions[index].text;
        feedback.text = "";
        for (int i = 0; i < 3; i++)
        {
            optionLabels[i].text = questions[index].options[i];
            optionButtons[i].gameObject.SetActive(true);
        }
        nextButton.gameObject.SetActive(false);
    }

    void Choose(int i)
    {
        if (step != Step.Ask) return;
        var q = questions[index];
        answers[index] = i;
        bool ok = i == q.correct;
        if (ok) score++;
        feedback.text = ok ? "Вірно" : "Невірно. Правильно: " + q.options[q.correct];
        feedback.color = ok ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 0.55f, 0.55f);
        foreach (var b in optionButtons) b.gameObject.SetActive(false);
        nextLabel.text = index == questions.Length - 1 ? "Завершити" : "Далі";
        nextButton.gameObject.SetActive(true);
        step = Step.Feedback;
    }

    void Next()
    {
        if (step == Step.Feedback)
        {
            index++;
            if (index >= questions.Length) ShowDone();
            else ShowQuestion();
        }
        else if (step == Step.Done)
        {
            root.SetActive(false);
        }
    }

    void ShowDone()
    {
        step = Step.Done;
        title.text = "Результат";
        body.text = "Правильних відповідей: " + score + " з " + questions.Length;
        bool passed = score >= 2;
        feedback.text = passed ? "Тест пройдено" : "Тест не пройдено";
        feedback.color = Color.white;
        nextLabel.text = "Закрити";

        var result = new WizardResult { score = score, total = questions.Length, answers = answers, passed = passed };
        string path = Path.Combine(Application.persistentDataPath, "wizard.json");
        File.WriteAllText(path, JsonUtility.ToJson(result));
        Debug.Log("Результат збережено: " + path);
    }

    TextMeshProUGUI MakeText(Transform parent, string name, Vector2 pos, Vector2 size, float fontSize, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return t;
    }

    Button MakeButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, out TextMeshProUGUI text)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.85f, 0.85f, 0.85f);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        text = MakeText(go.transform, "Text", Vector2.zero, size, 22, Color.black);
        text.text = label;
        return go.GetComponent<Button>();
    }
}

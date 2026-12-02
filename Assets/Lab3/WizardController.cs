using UnityEngine;
using UnityEngine.UI;

public enum WizardState { Intro, Question1, Question2, Question3, Result }

// Покроковий візард (state machine): Intro -> 3 запитання -> Result.
// Перевіряє відповіді, рахує помилки й час, у кінці фіксує результат у JSON.
public class WizardController : MonoBehaviour
{
    public Text title, body, feedback, progress, nextLabel;
    public Button[] options;
    public Button next, restart;
    public LabForm form;

    class Q { public string text; public string[] answers; public int correct; }

    Q[] questions;
    WizardState state;
    int score, errors;
    bool answered;
    float startTime;

    void Start()
    {
        questions = new[]
        {
            new Q { text = "Which three items must be placed on the altar?",
                    answers = new[] { "Spool, needle, fabric", "Candle, mirror, key", "Hood, rope, bell" }, correct = 0 },
            new Q { text = "When do the hooded figures speak to the player?",
                    answers = new[] { "At the very start", "Only when the shirt is finished", "They never speak" }, correct = 1 },
            new Q { text = "What happens when all three snap zones are filled?",
                    answers = new[] { "Nothing happens", "The scene restarts", "A seam appears and the figures turn to you" }, correct = 2 },
        };
        for (int i = 0; i < options.Length; i++) { int k = i; options[i].onClick.AddListener(() => Answer(k)); }
        next.onClick.AddListener(Next);
        restart.onClick.AddListener(() => { score = 0; errors = 0; Go(WizardState.Intro); });
        Go(WizardState.Intro);
    }

    void Go(WizardState s)
    {
        state = s;
        answered = false;
        feedback.text = ""; feedback.color = new Color(0.91f, 0.86f, 0.77f);
        foreach (var o in options) o.gameObject.SetActive(false);
        restart.gameObject.SetActive(false);
        next.gameObject.SetActive(true);
        next.interactable = true;
        progress.text = "STEP " + ((int)s + 1) + " / 5";
        Debug.Log("Візард: стан " + s);

        switch (s)
        {
            case WizardState.Intro:
                title.text = "BRIEFING";
                body.text = "Welcome to the atelier. Collect the spool, the needle and the fabric and place them on the altar. " +
                            "Then answer three short questions. Your result will be recorded.";
                nextLabel.text = "START";
                break;
            case WizardState.Question1:
            case WizardState.Question2:
            case WizardState.Question3:
                int qi = (int)s - 1;
                if (qi == 0) { score = 0; errors = 0; startTime = Time.time; }
                title.text = "QUESTION " + (qi + 1);
                body.text = questions[qi].text;
                for (int i = 0; i < options.Length; i++)
                {
                    options[i].gameObject.SetActive(true);
                    options[i].GetComponentInChildren<Text>().text = questions[qi].answers[i];
                }
                nextLabel.text = "NEXT";
                next.interactable = false;
                break;
            case WizardState.Result:
                float dur = Time.time - startTime;
                title.text = "RESULT";
                body.text = "Operator: " + (string.IsNullOrWhiteSpace(form.operatorId.text) ? "ANONYMOUS" : form.operatorId.text) +
                            "\nScore: " + score + " / 3\nErrors: " + errors + "\nTime: " + dur.ToString("0.0") + " s";
                var r = LabResultStore.Load();
                r.operatorId = string.IsNullOrWhiteSpace(form.operatorId.text) ? "ANONYMOUS" : form.operatorId.text.Trim();
                r.score = score; r.errors = errors; r.total = 3; r.durationSec = dur;
                r.wizardFinishedAt = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                LabResultStore.Save(r);
                feedback.text = "RESULT SAVED";
                next.gameObject.SetActive(false);
                restart.gameObject.SetActive(true);
                break;
        }
    }

    void Answer(int i)
    {
        if (answered || state == WizardState.Intro || state == WizardState.Result) return;
        answered = true;
        Q q = questions[(int)state - 1];
        if (i == q.correct) { score++; feedback.text = "CORRECT"; feedback.color = new Color(0.55f, 0.85f, 0.55f); }
        else { errors++; feedback.text = "WRONG   -   " + q.answers[q.correct]; feedback.color = new Color(0.95f, 0.4f, 0.4f); }
        Debug.Log("Відповідь " + (i == q.correct ? "вірна" : "хибна") + " (рахунок " + score + ", помилок " + errors + ")");
        next.interactable = true;
    }

    void Next()
    {
        if (state == WizardState.Result) return;
        Go((WizardState)((int)state + 1));
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Форма на панелі: перемикачі (Toggle), слайдер, поле вводу, кнопки Save / Reset.
// Слайдер керує яскравістю свічок у сцені в реальному часі.
public class LabForm : MonoBehaviour
{
    public Toggle tMaterials, tTools, tCandles;
    public Slider brightness;
    public InputField operatorId;
    public Button save, reset, generate;
    public Text brightnessLabel, status;

    public static bool Typing
    {
        get
        {
            var es = EventSystem.current;
            if (es == null || es.currentSelectedGameObject == null) return false;
            var f = es.currentSelectedGameObject.GetComponent<InputField>();
            return f != null && f.isFocused;
        }
    }

    CandleFlicker[] candles;

    void Start()
    {
        candles = FindObjectsByType<CandleFlicker>(FindObjectsSortMode.None);
        brightness.onValueChanged.AddListener(OnBrightness);
        save.onClick.AddListener(Save);
        reset.onClick.AddListener(ResetForm);
        generate.onClick.AddListener(() => { operatorId.text = "OP-" + Random.Range(1000, 9999); Say("ID GENERATED", false); });
        LoadSaved();
        OnBrightness(brightness.value);
    }

    void LoadSaved()
    {
        var r = LabResultStore.Load();
        operatorId.text = r.operatorId;
        tMaterials.isOn = r.materialsChecked; tTools.isOn = r.toolsReady; tCandles.isOn = r.candlesLit;
        brightness.value = r.candleLight > 0.05f ? r.candleLight : 1f;
    }

    void OnBrightness(float v)
    {
        brightnessLabel.text = "CANDLE LIGHT   " + Mathf.RoundToInt(v * 100f) + " %";
        if (candles == null) return;
        foreach (var c in candles) if (c != null) c.master = v;
    }

    void Say(string s, bool error)
    {
        status.color = error ? new Color(0.95f, 0.35f, 0.35f) : new Color(0.91f, 0.86f, 0.77f);
        status.text = s;
    }

    public void Save()
    {
        if (string.IsNullOrWhiteSpace(operatorId.text)) { Say("ENTER OPERATOR ID (OR PRESS GEN)", true); return; }
        var r = LabResultStore.Load();
        r.operatorId = operatorId.text.Trim();
        r.materialsChecked = tMaterials.isOn; r.toolsReady = tTools.isOn; r.candlesLit = tCandles.isOn;
        r.candleLight = brightness.value;
        r.formSavedAt = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        LabResultStore.Save(r);
        Say("SAVED   " + System.DateTime.Now.ToString("HH:mm:ss"), false);
    }

    public void ResetForm()
    {
        operatorId.text = "";
        tMaterials.isOn = false; tTools.isOn = false; tCandles.isOn = false;
        brightness.value = 1f;
        Say("FORM RESET", false);
        Debug.Log("Форму скинуто");
    }
}

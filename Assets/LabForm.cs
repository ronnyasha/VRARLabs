using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

[System.Serializable]
public class FormData
{
    public bool option;
    public float level;
    public string note;
}

public class LabForm : MonoBehaviour
{
    public Toggle toggle;
    public Slider slider;
    public TMP_InputField input;

    public void Save()
    {
        var d = new FormData { option = toggle.isOn, level = slider.value, note = input.text };
        string path = Path.Combine(Application.persistentDataPath, "form.json");
        File.WriteAllText(path, JsonUtility.ToJson(d));
        Debug.Log("Збережено: " + path);
    }

    public void ResetForm()
    {
        toggle.isOn = false;
        slider.value = 0;
        input.text = "";
    }
}
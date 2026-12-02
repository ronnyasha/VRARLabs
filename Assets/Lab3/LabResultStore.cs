using System;
using System.IO;
using UnityEngine;

// Результат ЛР3 (форма + візард) зберігається у JSON-файл. Далі, в ЛР5, цей пакет піде на сервер POST-запитом.
[Serializable]
public class LabResult
{
    public string operatorId = "";
    public bool materialsChecked, toolsReady, candlesLit;
    public float candleLight = 1f;
    public string formSavedAt = "";
    public int score, errors, total;
    public float durationSec;
    public string wizardFinishedAt = "";
}

public static class LabResultStore
{
    public static string FilePath { get { return Application.persistentDataPath + "/lab3_result.json"; } }

    public static LabResult Load()
    {
        try
        {
            if (File.Exists(FilePath)) return JsonUtility.FromJson<LabResult>(File.ReadAllText(FilePath));
        }
        catch (Exception e) { Debug.LogWarning("Не вдалося прочитати результат: " + e.Message); }
        return new LabResult();
    }

    public static void Save(LabResult r)
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(r, true));
            Debug.Log("Результат збережено: " + FilePath + "\n" + JsonUtility.ToJson(r));
        }
        catch (Exception e) { Debug.LogWarning("Не вдалося зберегти результат: " + e.Message); }
    }
}

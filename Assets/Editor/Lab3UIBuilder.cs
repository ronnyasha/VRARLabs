using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;

// Tools -> Build Lab 3 UI: бере сцену ChapelVR, зберігає її як ChapelUI і додає просторовий інтерфейс (ЛР3).
public static class Lab3UIBuilder
{
    static Font font;
    static readonly Color Bg = Hex("#141016"), Bar = Hex("#5b1a2a"), Btn = Hex("#7a2238"), Cream = Hex("#e8dcc4"), Field = Hex("#2b2429");

    static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

    static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Text Label(string name, Transform parent, string text, int size, Vector2 pos, Vector2 box, TextAnchor al, Color? col = null)
    {
        var rt = Rect(name, parent, pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.text = text; t.fontSize = size; t.alignment = al; t.color = col ?? Cream;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static Image Panel(string name, Transform parent, Vector2 pos, Vector2 size, Color c)
    {
        var rt = Rect(name, parent, pos, size);
        var im = rt.gameObject.AddComponent<Image>(); im.color = c; im.raycastTarget = false;
        return im;
    }

    static void Colors(Selectable s)
    {
        var cb = s.colors;
        cb.normalColor = new Color(0.85f, 0.85f, 0.85f); cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.6f, 0.6f, 0.6f); cb.selectedColor = new Color(0.9f, 0.9f, 0.9f);
        cb.fadeDuration = 0.05f; s.colors = cb;
        var nav = s.navigation; nav.mode = Navigation.Mode.None; s.navigation = nav; // стрілки не мають перемикати виділення UI
    }

    static Button MakeButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, int fs, Color bg)
    {
        var go = DefaultControls.CreateButton(new DefaultControls.Resources());
        go.name = name;
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        go.GetComponent<Image>().color = bg;
        var t = go.GetComponentInChildren<Text>();
        t.font = font; t.text = label; t.fontSize = fs; t.color = Cream; t.alignment = TextAnchor.MiddleCenter;
        var b = go.GetComponent<Button>(); Colors(b);
        return b;
    }

    static Toggle MakeToggle(string name, Transform parent, string label, Vector2 pos)
    {
        var go = DefaultControls.CreateToggle(new DefaultControls.Resources());
        go.name = name;
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(420, 40);
        var tg = go.GetComponent<Toggle>();
        var bg = go.transform.Find("Background").GetComponent<Image>();
        bg.color = Field; var brt = (RectTransform)bg.transform; brt.sizeDelta = new Vector2(34, 34); brt.anchoredPosition = new Vector2(20, -20);
        var ck = bg.transform.Find("Checkmark").GetComponent<Image>(); ck.color = Hex("#c0364f");
        ((RectTransform)ck.transform).sizeDelta = new Vector2(22, 22);
        var t = go.transform.Find("Label").GetComponent<Text>();
        t.font = font; t.text = label; t.fontSize = 26; t.color = Cream;
        var lrt = (RectTransform)t.transform; lrt.offsetMin = new Vector2(52, 0); lrt.offsetMax = new Vector2(0, 0);
        tg.isOn = false; Colors(tg);
        return tg;
    }

    static Slider MakeSlider(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.name = name;
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        var s = go.GetComponent<Slider>();
        go.transform.Find("Background").GetComponent<Image>().color = Field;
        go.transform.Find("Fill Area/Fill").GetComponent<Image>().color = Hex("#a02a45");
        var h = go.transform.Find("Handle Slide Area/Handle").GetComponent<Image>(); h.color = Cream;
        ((RectTransform)h.transform).sizeDelta = new Vector2(26, 40);
        s.minValue = 0.2f; s.maxValue = 2f; s.value = 1f; Colors(s);
        return s;
    }

    static InputField MakeInput(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = DefaultControls.CreateInputField(new DefaultControls.Resources());
        go.name = name;
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        go.GetComponent<Image>().color = Field;
        var f = go.GetComponent<InputField>();
        var tx = f.textComponent; tx.font = font; tx.fontSize = 26; tx.color = Cream;
        var ph = go.transform.Find("Placeholder").GetComponent<Text>(); ph.font = font; ph.fontSize = 26; ph.text = "type or press GEN"; ph.color = new Color(1, 1, 1, 0.35f);
        f.characterLimit = 14; Colors(f);
        return f;
    }

    static Material Mat(string name, Color c)
    {
        string path = "Assets/Lab3/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", c);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Transform Sphere(string name, Transform parent, float size, Material m)
    {
        var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        s.name = name; s.transform.SetParent(parent, false); s.transform.localScale = Vector3.one * size;
        Object.DestroyImmediate(s.GetComponent<Collider>());
        s.GetComponent<Renderer>().sharedMaterial = m;
        return s.transform;
    }

    static void AddTarget(GameObject go, string title, string body)
    {
        var t = go.GetComponent<InfoCardTarget>(); if (t == null) t = go.AddComponent<InfoCardTarget>();
        t.title = title; t.body = body;
        EditorUtility.SetDirty(t);
    }

    [MenuItem("Tools/Build Lab 3 UI")]
    public static void Build()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!AssetDatabase.IsValidFolder("Assets/Lab3")) AssetDatabase.CreateFolder("Assets", "Lab3");
        if (!AssetDatabase.IsValidFolder("Assets/Lab3/Materials")) AssetDatabase.CreateFolder("Assets/Lab3", "Materials");

        const string src = "Assets/Scenes/ChapelVR.unity", dst = "Assets/Scenes/ChapelUI.unity";
        var cur = EditorSceneManager.GetActiveScene();
        if (cur.path != dst)
        {
            if (cur.path != src) cur = EditorSceneManager.OpenScene(src, OpenSceneMode.Single);
            EditorSceneManager.SaveScene(cur, dst);
        }
        var old = GameObject.Find("Lab3UI"); if (old != null) Object.DestroyImmediate(old);

        var rig = Object.FindFirstObjectByType<OVRCameraRig>();
        if (rig == null) { Debug.LogError("OVRCameraRig не знайдено - відкрий сцену ChapelVR"); return; }

        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var root = new GameObject("Lab3UI").transform;

        // ---------- панель ----------
        var panelGo = new GameObject("SpatialPanel"); panelGo.transform.SetParent(root, false);
        var cvGo = new GameObject("PanelCanvas", typeof(RectTransform), typeof(Canvas));
        cvGo.transform.SetParent(panelGo.transform, false);
        var canvas = cvGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
        var crt = (RectTransform)cvGo.transform; crt.sizeDelta = new Vector2(800, 560); crt.localScale = Vector3.one * 0.0012f;
        crt.position = new Vector3(0, 1.5f, 5f);
        Panel("Background", crt, Vector2.zero, new Vector2(800, 560), Bg);
        Panel("TopBar", crt, new Vector2(0, 245), new Vector2(800, 70), Bar);
        Label("Title", crt, "ATELIER  TERMINAL", 32, new Vector2(-215, 245), new Vector2(380, 60), TextAnchor.MiddleLeft);
        var tabForm = MakeButton("TabForm", crt, "FORM", new Vector2(80, 245), new Vector2(130, 46), 24, Btn);
        var tabWiz = MakeButton("TabWizard", crt, "WIZARD", new Vector2(225, 245), new Vector2(130, 46), 24, Btn);
        var close = MakeButton("Close", crt, "X", new Vector2(350, 245), new Vector2(56, 46), 26, Hex("#3a1520"));

        // ---------- сторінка "форма" ----------
        var form = Rect("FormPage", crt, Vector2.zero, new Vector2(800, 490));
        Label("FormTitle", form, "PROTOCOL  FORM", 30, new Vector2(-250, 150), new Vector2(300, 40), TextAnchor.MiddleLeft);
        Label("OpLabel", form, "OPERATOR ID", 26, new Vector2(-250, 85), new Vector2(240, 40), TextAnchor.MiddleLeft);
        var inp = MakeInput("OperatorInput", form, new Vector2(30, 85), new Vector2(300, 48));
        var gen = MakeButton("GenButton", form, "GEN", new Vector2(240, 85), new Vector2(110, 48), 24, Btn);
        var t1 = MakeToggle("ToggleMaterials", form, "Materials checked", new Vector2(-140, 25));
        var t2 = MakeToggle("ToggleTools", form, "Tools ready", new Vector2(-140, -25));
        var t3 = MakeToggle("ToggleCandles", form, "Candles lit", new Vector2(-140, -75));
        var bl = Label("BrightnessLabel", form, "CANDLE LIGHT   100 %", 26, new Vector2(-190, -130), new Vector2(360, 40), TextAnchor.MiddleLeft);
        var sl = MakeSlider("BrightnessSlider", form, new Vector2(170, -130), new Vector2(340, 36));
        var save = MakeButton("SaveButton", form, "SAVE", new Vector2(-120, -190), new Vector2(210, 56), 28, Btn);
        var reset = MakeButton("ResetButton", form, "RESET", new Vector2(120, -190), new Vector2(210, 56), 28, Hex("#3a1520"));
        var st = Label("Status", form, "", 24, new Vector2(0, -235), new Vector2(700, 36), TextAnchor.MiddleCenter);

        var lf = form.gameObject.AddComponent<LabForm>();
        lf.tMaterials = t1; lf.tTools = t2; lf.tCandles = t3; lf.brightness = sl; lf.operatorId = inp;
        lf.save = save; lf.reset = reset; lf.generate = gen; lf.brightnessLabel = bl; lf.status = st;

        // ---------- сторінка "візард" ----------
        var wiz = Rect("WizardPage", crt, Vector2.zero, new Vector2(800, 490));
        var wTitle = Label("WizTitle", wiz, "BRIEFING", 34, new Vector2(-150, 170), new Vector2(480, 50), TextAnchor.MiddleLeft);
        var wProg = Label("WizProgress", wiz, "STEP 1 / 5", 24, new Vector2(280, 170), new Vector2(200, 40), TextAnchor.MiddleRight, Hex("#b9a98d"));
        var wBody = Label("WizBody", wiz, "", 24, new Vector2(0, 85), new Vector2(720, 130), TextAnchor.UpperLeft);
        var opts = new Button[3];
        for (int i = 0; i < 3; i++) opts[i] = MakeButton("Option" + (i + 1), wiz, "", new Vector2(0, -10 - i * 58), new Vector2(700, 48), 24, Hex("#3a2a31"));
        var wFb = Label("WizFeedback", wiz, "", 24, new Vector2(-90, -195), new Vector2(520, 40), TextAnchor.MiddleLeft);
        var wNext = MakeButton("NextButton", wiz, "START", new Vector2(285, -215), new Vector2(190, 56), 26, Btn);
        var wRestart = MakeButton("RestartButton", wiz, "RESTART", new Vector2(285, -215), new Vector2(190, 56), 26, Btn);
        var wc = wiz.gameObject.AddComponent<WizardController>();
        wc.title = wTitle; wc.body = wBody; wc.feedback = wFb; wc.progress = wProg; wc.nextLabel = wNext.GetComponentInChildren<Text>();
        wc.options = opts; wc.next = wNext; wc.restart = wRestart; wc.form = lf;

        var sp = panelGo.AddComponent<SpatialPanel>();
        sp.rig = rig; sp.canvasRect = crt; sp.formPage = form.gameObject; sp.wizardPage = wiz.gameObject;
        sp.tabForm = tabForm; sp.tabWizard = tabWiz; sp.closeButton = close;

        // ---------- інформаційна картка ----------
        var cardGo = new GameObject("InfoCard"); cardGo.transform.SetParent(root, false);
        var cc = new GameObject("CardCanvas", typeof(RectTransform), typeof(Canvas)); cc.transform.SetParent(cardGo.transform, false);
        cc.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var ccr = (RectTransform)cc.transform; ccr.sizeDelta = new Vector2(420, 210); ccr.localScale = Vector3.one * 0.001f;
        Panel("CardBg", ccr, Vector2.zero, new Vector2(420, 210), new Color(0.08f, 0.06f, 0.08f, 0.92f));
        Panel("CardAccent", ccr, new Vector2(0, 92), new Vector2(420, 26), Bar);
        var cTitle = Label("CardTitle", ccr, "", 26, new Vector2(0, 92), new Vector2(400, 26), TextAnchor.MiddleCenter);
        var cBody = Label("CardBody", ccr, "", 22, new Vector2(0, -15), new Vector2(380, 150), TextAnchor.UpperLeft);
        var ic = cardGo.AddComponent<InfoCard>(); ic.cardRoot = cc; ic.title = cTitle; ic.body = cBody;

        // ---------- курсор, промінь, кінчик пальця ----------
        var laserM = Mat("Laser", Cream); var retM = Mat("Reticle", Hex("#ffffff")); var tipM = Mat("PokeTip", Hex("#c0364f"));
        var ptrGo = new GameObject("SpatialPointer"); ptrGo.transform.SetParent(root, false);
        var ret = Sphere("Reticle", ptrGo.transform, 0.012f, retM);
        var tip = Sphere("PokeTip", ptrGo.transform, 0.02f, tipM);
        var lr = ptrGo.AddComponent<LineRenderer>(); lr.sharedMaterial = laserM; lr.widthMultiplier = 0.004f; lr.positionCount = 2; lr.enabled = false;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var pointer = ptrGo.AddComponent<SpatialPointer>();
        pointer.rig = rig; pointer.panel = sp; pointer.card = ic; pointer.laser = lr; pointer.reticle = ret; pointer.pokeTip = tip;

        // ---------- інфо-картки для 3D-об'єктів ----------
        var texts = new System.Collections.Generic.Dictionary<string, string[]>
        {
            { "Spool",  new[] { "SPOOL",  "Black waxed thread.\nSnap zone: right of the altar.\nStatus: required." } },
            { "Needle", new[] { "NEEDLE", "Steel needle with one eye.\nSnap zone: left of the altar.\nStatus: required." } },
            { "Fabric", new[] { "FABRIC", "White longsleeve panel.\nSnap zone: centre of the altar.\nStatus: required." } },
        };
        foreach (var kv in texts)
        {
            var go = GameObject.Find(kv.Key);
            if (go != null) AddTarget(go, kv.Value[0], kv.Value[1]); else Debug.LogWarning("Не знайдено об'єкт " + kv.Key);
        }
        foreach (var z in Object.FindObjectsByType<SnapZone>(FindObjectsSortMode.None))
            AddTarget(z.gameObject, "SNAP ZONE", "Accepts only: " + z.requiredName + "\nPlace the item here\nto fix it on the altar.");

        // ---------- підказка біля точки телепортації ----------
        var hint = new GameObject("TerminalHint"); hint.transform.SetParent(root, false);
        hint.transform.position = new Vector3(-2.6f, 1.8f, 3.2f);
        var tm = hint.AddComponent<TextMesh>();
        tm.font = font; hint.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        tm.fontSize = 80; tm.characterSize = 0.018f; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
        tm.color = Cream; tm.text = "PRESS  M  -  ATELIER TERMINAL\n(LEFT  MENU  BUTTON)\nARROWS  MOVE  THE  CURSOR   -   E  CLICK";

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("Lab3: просторовий інтерфейс побудовано, сцена ChapelUI збережена");
    }
}

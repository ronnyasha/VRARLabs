using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Просторова панель-планшет (World-Space Canvas). Відкривається кнопкою Menu лівого контролера (у симуляторі - клавіша M),
// з'являється перед обличчям користувача. Має дві сторінки: форма та візард.
public class SpatialPanel : MonoBehaviour
{
    public OVRCameraRig rig;
    public RectTransform canvasRect;
    public GameObject formPage, wizardPage;
    public Button tabForm, tabWizard, closeButton;
    public float distance = 1.05f;
    public float heightOffset = -0.12f;

    public bool IsOpen { get; private set; }

    void Start()
    {
        if (tabForm != null) tabForm.onClick.AddListener(() => SetPage(0));
        if (tabWizard != null) tabWizard.onClick.AddListener(() => SetPage(1));
        if (closeButton != null) closeButton.onClick.AddListener(() => Show(false));
        SetPage(0);
        Show(false);
    }

    void Update()
    {
        bool menu = OVRInput.GetDown(OVRInput.Button.Start) || (!LabForm.Typing && Input.GetKeyDown(KeyCode.M));
        if (menu) Show(!IsOpen);
    }

    public void Show(bool on)
    {
        IsOpen = on;
        canvasRect.gameObject.SetActive(on);
        if (on) Place();
        Debug.Log(on ? "Панель відкрито" : "Панель закрито");
    }

    // ставимо панель перед користувачем на рівні очей, повернуту до нього
    void Place()
    {
        Transform eye = rig.centerEyeAnchor;
        Vector3 fwd = eye.forward; fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        fwd.Normalize();
        Vector3 pos = eye.position + fwd * distance + Vector3.up * heightOffset;
        canvasRect.position = pos;
        canvasRect.rotation = Quaternion.LookRotation(fwd);
    }

    public void SetPage(int i)
    {
        formPage.SetActive(i == 0);
        wizardPage.SetActive(i == 1);
    }

    public void GetSelectables(List<Selectable> list)
    {
        list.Clear();
        canvasRect.GetComponentsInChildren<Selectable>(false, list);
    }
}

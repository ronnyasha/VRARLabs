using UnityEngine;

// Відкриває / ховає панель за кнопкою меню на контролері (або клавішею M).
// При відкритті панель з'являється перед обличчям гравця.
public class PanelMenu : MonoBehaviour
{
    public GameObject panel;          // Canvas, який показуємо
    public float distance = 1.2f;     // відстань від гравця до панелі
    public float height = -0.1f;      // нижче рівня очей (м)

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Update()
    {
        bool press = OVRInput.GetDown(OVRInput.Button.Start)
                  || Input.GetKeyDown(KeyCode.M);
        if (!press || panel == null) return;

        bool show = !panel.activeSelf;
        panel.SetActive(show);
        if (show) Place();
    }

    void Place()
    {
        Transform eye = Camera.main.transform;
        Vector3 flat = eye.forward;
        flat.y = 0f;
        flat.Normalize();
        panel.transform.position = eye.position + flat * distance + Vector3.up * height;
        panel.transform.rotation = Quaternion.LookRotation(flat);   // дивиться на гравця
    }
}

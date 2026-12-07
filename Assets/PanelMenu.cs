using UnityEngine;
using System.Runtime.InteropServices;

public class PanelMenu : MonoBehaviour
{
    public GameObject panel;
    public float distance = 1.2f;
    public float height = -0.1f;

#if UNITY_EDITOR_WIN
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int vKey);
    bool mWasDown;
#endif

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Update()
    {
        bool press = OVRInput.GetDown(OVRInput.Button.Start);
        try { press |= Input.GetKeyDown(KeyCode.M); } catch { }
#if UNITY_EDITOR_WIN
        bool mDown = (GetAsyncKeyState(0x4D) & 0x8000) != 0;
        if (mDown && !mWasDown) press = true;
        mWasDown = mDown;
#endif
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
        panel.transform.rotation = Quaternion.LookRotation(flat);
    }
}

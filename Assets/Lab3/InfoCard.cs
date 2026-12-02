using UnityEngine;
using UnityEngine.UI;

// Одна спільна спливаюча картка (World-Space Canvas): показується над об'єктом, на який наведено промінь.
public class InfoCard : MonoBehaviour
{
    public GameObject cardRoot;
    public Text title, body;

    InfoCardTarget current;
    float hideAt;

    void Start() { if (cardRoot != null) cardRoot.SetActive(false); }

    public void Show(InfoCardTarget t)
    {
        if (t == null || cardRoot == null) return;
        if (t != current)
        {
            current = t;
            title.text = t.title;
            body.text = t.body;
            Debug.Log("Картка: " + t.title);
        }
        Collider c = t.GetComponent<Collider>();
        if (c == null) c = t.GetComponentInChildren<Collider>();
        Vector3 p = c != null ? c.bounds.center + Vector3.up * (c.bounds.extents.y + 0.2f)
                              : t.transform.position + Vector3.up * 0.4f;
        transform.position = p;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 d = p - cam.transform.position; d.y = 0f;
            if (d.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(d);
        }
        hideAt = Time.time + 0.25f;
        if (!cardRoot.activeSelf) cardRoot.SetActive(true);
    }

    void Update()
    {
        if (cardRoot != null && cardRoot.activeSelf && Time.time > hideAt) { cardRoot.SetActive(false); current = null; }
    }
}

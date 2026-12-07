using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TeleportAnchor : MonoBehaviour
{
    public Color idleColor = new Color(0.4f, 0.8f, 1f);
    public Color aimedColor = Color.white;
    public float glow = 2.5f;

    Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) rend.material.EnableKeyword("_EMISSION");
        SetAimed(false);
    }

    public void SetAimed(bool aimed)
    {
        if (rend == null) return;
        rend.material.color = aimed ? aimedColor : idleColor;
        rend.material.SetColor("_EmissionColor", aimed ? aimedColor * glow : Color.black);
    }
}

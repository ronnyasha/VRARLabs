using UnityEngine;

public class GazeTeleport : MonoBehaviour
{
    public OVRCameraRig rig;
    public float dwellTime = 1.5f;
    public float maxDistance = 15f;
    TeleportAnchor aimed;
    float timer;
    Transform cursor;   // маленька точка-курсор там, куди дивиться гравець

    void Start()
    {
        GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dot.name = "GazeCursor";
        Destroy(dot.GetComponent<Collider>());
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        Material m = new Material(sh);
        m.color = Color.white;
        dot.GetComponent<Renderer>().material = m;
        cursor = dot.transform;
        cursor.gameObject.SetActive(false);
    }

    void Update()
    {
        if (rig == null) return;
        Transform eye = rig.centerEyeAnchor;
        TeleportAnchor hitAnchor = null;
        RaycastHit hit;
        bool hasHit = Physics.Raycast(eye.position, eye.forward, out hit, maxDistance,
                                      ~0, QueryTriggerInteraction.Collide);
        if (hasHit)
            hitAnchor = hit.collider.GetComponentInParent<TeleportAnchor>();

        // курсор: точка на поверхні, куди дивимось (однакового розміру на екрані)
        if (cursor != null)
        {
            cursor.gameObject.SetActive(hasHit);
            if (hasHit)
            {
                cursor.position = hit.point + hit.normal * 0.005f;
                cursor.localScale = Vector3.one * (hit.distance * 0.012f);
            }
        }

        if (hitAnchor != aimed)
        {
            if (aimed != null) aimed.SetAimed(false);
            aimed = hitAnchor;
            timer = 0f;
            if (aimed != null) aimed.SetAimed(true);
        }
        if (aimed == null) return;

        timer += Time.deltaTime;
        bool press = OVRInput.GetDown(OVRInput.Button.One)
                  || Input.GetKeyDown(KeyCode.T);
        if (timer >= dwellTime || press)
        {
            Teleport(aimed.transform.position);
            aimed.SetAimed(false);
            aimed = null;
            timer = 0f;
        }
    }

    void Teleport(Vector3 target)
    {
        Vector3 offset = rig.centerEyeAnchor.position - rig.transform.position;
        // висота камери береться з точки телепортації (щоб можна було піднятися на платформу вівтаря)
        rig.transform.position = new Vector3(target.x - offset.x,
            target.y - 0.02f, target.z - offset.z);
        Debug.Log("Телепорт у точку " + target);
    }
}

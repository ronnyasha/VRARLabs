using UnityEngine;

public class GazeTeleport : MonoBehaviour
{
    public OVRCameraRig rig;
    public float dwellTime = 1.5f;
    public float maxDistance = 15f;
    TeleportAnchor aimed;
    float timer;

    void Update()
    {
        if (rig == null) return;

        // F8 - тестова клавіша: телепорт на першу точку в сцені
        if (Input.GetKeyDown(KeyCode.F8))
        {
            TeleportAnchor any = FindFirstObjectByType<TeleportAnchor>();
            if (any != null) Teleport(any.transform.position);
        }

        Transform eye = rig.centerEyeAnchor;
        TeleportAnchor hitAnchor = null;
        // промінь проходить крізь тригери (предмети, слоти), блокують тільки тверді об'єкти
        RaycastHit[] hits = Physics.RaycastAll(eye.position, eye.forward, maxDistance,
                                               ~0, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var h in hits)
        {
            TeleportAnchor ta = h.collider.GetComponentInParent<TeleportAnchor>();
            if (ta != null) { hitAnchor = ta; break; }
            if (!h.collider.isTrigger) break;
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

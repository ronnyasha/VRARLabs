using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(Collider))]
public class SnapZone : MonoBehaviour
{
    public string requiredName = "";
    public float pullRadius = 0.3f;
    public Transform snapPoint;
    public string label = "";

    Transform labelObj;

    private Grabbable current;
    private Rigidbody currentRb;
    private Grabbable wanted;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void Start()
    {
        BuildMarker();
        if (requiredName != "")
        {
            GameObject g = GameObject.Find(requiredName);
            if (g != null) wanted = g.GetComponent<Grabbable>();
        }
    }

    void BuildMarker()
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");

        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "ZoneMarker";
        Destroy(disc.GetComponent<Collider>());
        disc.transform.SetParent(transform, false);
        disc.transform.localPosition = new Vector3(0f, -0.195f, 0f);
        disc.transform.localScale = new Vector3(0.3f, 0.003f, 0.3f);
        Material m = new Material(sh);
        m.color = new Color(0.91f, 0.86f, 0.77f);
        disc.GetComponent<Renderer>().material = m;

        if (label == "") return;
        GameObject t = new GameObject("ZoneLabel");
        t.transform.SetParent(transform, false);
        t.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        TextMesh tm = t.AddComponent<TextMesh>();
        tm.text = label;
        tm.fontSize = 64;
        tm.characterSize = 0.02f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = Color.white;
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = f;
        t.GetComponent<MeshRenderer>().material = f.material;
        labelObj = t.transform;
    }

    public bool Occupied { get { return current != null; } }

    Transform Point()
    {
        return snapPoint != null ? snapPoint : transform;
    }

    void Take(Grabbable grabbable)
    {
        current = grabbable;
        currentRb = grabbable.GetComponent<Rigidbody>();
        if (currentRb != null)
        {
            currentRb.linearVelocity = Vector3.zero;
            currentRb.angularVelocity = Vector3.zero;
            currentRb.useGravity = false;
        }
        Debug.Log("Предмет " + current.name + " став у Snap Zone " + name);
    }

    void OnTriggerStay(Collider other)
    {
        if (current != null) return;

        Grabbable grabbable = other.GetComponentInParent<Grabbable>();
        if (grabbable == null) return;
        if (requiredName != "" && grabbable.name != requiredName) return;
        if (grabbable.SelectingPointsCount > 0) return;

        Take(grabbable);
    }

    void Update()
    {
        if (labelObj != null && Camera.main != null)
            labelObj.rotation = Quaternion.LookRotation(labelObj.position - Camera.main.transform.position);

        if (current == null)
        {
            if (wanted != null && wanted.SelectingPointsCount == 0 &&
                Vector3.Distance(wanted.transform.position, Point().position) < pullRadius)
                Take(wanted);
            return;
        }

        if (current.SelectingPointsCount > 0)
        {
            if (currentRb != null) currentRb.useGravity = true;
            Debug.Log("Предмет " + current.name + " забрали з Snap Zone " + name);
            current = null;
            currentRb = null;
            return;
        }

        current.transform.position = Point().position;
        current.transform.rotation = Point().rotation;
    }
}

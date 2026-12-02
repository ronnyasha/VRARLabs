using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Взаємодія з просторовим UI та 3D-об'єктами:
//  1) Ray Interactor - дистанційний промінь (контролер або погляд). Тригер / клавіша E = натиснути.
//  2) Direct Poke   - прямий дотик кінчиком пальця (PokeTip) до панелі; спрацьовує, коли кінчик проходить площину панелі.
//  3) Hover-картки  - при наведенні променя на 3D-об'єкт з InfoCardTarget з'являється InfoCard.
// Тестові клавіші в симуляторі: M - відкрити панель, стрілки - рухати курсор, C - в центр, E - натиснути,
// R - промінь від контролера/погляду, P - віртуальний дотик.
public class SpatialPointer : MonoBehaviour
{
    public OVRCameraRig rig;
    public SpatialPanel panel;
    public InfoCard card;
    public LineRenderer laser;
    public Transform reticle;
    public Transform pokeTip;
    public bool useController = false;
    public float maxDistance = 12f;

    Selectable hover, pressed;
    Vector2 aim; // зміщення променя стрілками (кутові градуси): керування курсором без миші
    bool prevHeld, pokeLatched;
    float pokeAnim = -1f;
    Vector3 pokePoint;
    readonly List<Selectable> tmp = new List<Selectable>();

    Transform Origin { get { return useController ? rig.rightHandAnchor : rig.centerEyeAnchor; } }

    void Update()
    {
        if (rig == null || panel == null) return;
        bool typing = LabForm.Typing;
        if (!typing && Input.GetKeyDown(KeyCode.R))
        {
            useController = !useController;
            Debug.Log("Промінь: " + (useController ? "від контролера" : "від погляду"));
        }

        Transform o = Origin;
        if (!typing)
        {
            float dt = Time.deltaTime * 45f;
            if (Input.GetKey(KeyCode.RightArrow)) aim.x += dt;
            if (Input.GetKey(KeyCode.LeftArrow)) aim.x -= dt;
            if (Input.GetKey(KeyCode.UpArrow)) aim.y += dt;
            if (Input.GetKey(KeyCode.DownArrow)) aim.y -= dt;
            if (Input.GetKeyDown(KeyCode.C)) aim = Vector2.zero;
            aim.x = Mathf.Clamp(aim.x, -40f, 40f); aim.y = Mathf.Clamp(aim.y, -30f, 30f);
        }
        Ray ray = new Ray(o.position, o.rotation * Quaternion.Euler(-aim.y, aim.x, 0f) * Vector3.forward);

        // 1) що перед нами у світі: найближчий InfoCardTarget або тверда поверхня
        float worldDist = maxDistance;
        InfoCardTarget ct = null;
        RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, ~0, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var h in hits)
        {
            var t = h.collider.GetComponentInParent<InfoCardTarget>();
            if (t != null) { ct = t; worldDist = h.distance; break; }
            if (!h.collider.isTrigger) { worldDist = h.distance; break; }
        }

        // 2) перетин променя з площиною панелі
        bool onPanel = false;
        Selectable target = null;
        Vector3 pp = Vector3.zero;
        float panelDist = 0f;
        if (panel.IsOpen)
        {
            Transform pt = panel.canvasRect;
            Plane pl = new Plane(pt.forward, pt.position);
            float enter;
            if (pl.Raycast(ray, out enter) && enter > 0f && enter < worldDist)
            {
                pp = ray.GetPoint(enter);
                Vector3 lp = pt.InverseTransformPoint(pp);
                if (panel.canvasRect.rect.Contains(new Vector2(lp.x, lp.y)))
                {
                    onPanel = true; panelDist = enter;
                    target = Pick(pp);
                }
            }
        }
        SetHover(panel.IsOpen ? target : null);

        // картка при наведенні на 3D-об'єкт
        if (!onPanel && ct != null && card != null) card.Show(ct);

        // 3) натискання: тригер контролера або клавіша E
        bool held = OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger) || OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger)
                    || (!typing && Input.GetKey(KeyCode.E));
        bool down = held && !prevHeld, up = !held && prevHeld;
        prevHeld = held;
        if (down && target != null) Press(target, pp);
        if (held && pressed is Slider && panel.IsOpen) SetSlider((Slider)pressed, SlidePoint(ray, pp, onPanel));
        if (up && pressed != null) Release();

        UpdatePoke(onPanel, pp, typing);

        // візуалізація променя
        float dist = onPanel ? panelDist : (worldDist < maxDistance ? worldDist : 3f);
        Vector3 end = ray.GetPoint(dist);
        if (reticle != null)
        {
            reticle.position = end;
            reticle.localScale = Vector3.one * (0.012f * Mathf.Max(1f, dist));
        }
        if (laser != null)
        {
            laser.enabled = useController;
            laser.positionCount = 2;
            laser.SetPosition(0, o.position);
            laser.SetPosition(1, end);
        }
    }

    Vector3 SlidePoint(Ray ray, Vector3 pp, bool onPanel)
    {
        if (onPanel) return pp;
        Transform pt = panel.canvasRect;
        Plane pl = new Plane(pt.forward, pt.position);
        float e;
        return pl.Raycast(ray, out e) ? ray.GetPoint(e) : pp;
    }

    Selectable Pick(Vector3 world)
    {
        Selectable best = null;
        panel.GetSelectables(tmp);
        foreach (var s in tmp)
        {
            if (!s.IsInteractable() || !s.gameObject.activeInHierarchy) continue;
            var rt = (RectTransform)s.transform;
            if (rt.rect.Contains(rt.InverseTransformPoint(world))) best = s; // пізніший в ієрархії = зверху
        }
        return best;
    }

    PointerEventData NewEvent() { return new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }; }

    void SetHover(Selectable s)
    {
        if (s == hover) return;
        if (hover != null) ExecuteEvents.Execute(hover.gameObject, NewEvent(), ExecuteEvents.pointerExitHandler);
        hover = s;
        if (hover != null) ExecuteEvents.Execute(hover.gameObject, NewEvent(), ExecuteEvents.pointerEnterHandler);
    }

    void Press(Selectable s, Vector3 wp)
    {
        pressed = s;
        EventSystem.current.SetSelectedGameObject(s.gameObject);
        ExecuteEvents.Execute(s.gameObject, NewEvent(), ExecuteEvents.pointerDownHandler);
        if (s is Slider) SetSlider((Slider)s, wp);
    }

    void Release()
    {
        var s = pressed; pressed = null;
        ExecuteEvents.Execute(s.gameObject, NewEvent(), ExecuteEvents.pointerUpHandler);
        if (s == hover && !(s is Slider)) ExecuteEvents.Execute(s.gameObject, NewEvent(), ExecuteEvents.pointerClickHandler);
    }

    void Click(Selectable s, Vector3 wp)
    {
        var ped = NewEvent();
        EventSystem.current.SetSelectedGameObject(s.gameObject);
        ExecuteEvents.Execute(s.gameObject, ped, ExecuteEvents.pointerDownHandler);
        if (s is Slider) SetSlider((Slider)s, wp);
        ExecuteEvents.Execute(s.gameObject, ped, ExecuteEvents.pointerUpHandler);
        if (!(s is Slider)) ExecuteEvents.Execute(s.gameObject, ped, ExecuteEvents.pointerClickHandler);
    }

    void SetSlider(Slider sl, Vector3 wp)
    {
        var rt = (RectTransform)sl.transform;
        Vector3 l = rt.InverseTransformPoint(wp);
        sl.normalizedValue = Mathf.InverseLerp(rt.rect.xMin, rt.rect.xMax, l.x);
    }

    // Direct Poke: кінчик "пальця" проходить площину панелі -> натискання елемента під ним
    void UpdatePoke(bool onPanel, Vector3 pp, bool typing)
    {
        if (pokeTip == null) return;
        pokeTip.gameObject.SetActive(panel.IsOpen);
        if (!panel.IsOpen) { pokeAnim = -1f; pokeLatched = false; return; }

        Transform pt = panel.canvasRect;
        Vector3 front = -pt.forward; // бік панелі, з якого дивиться користувач

        // P - віртуальний палець для тесту без шолома: підлітає до точки під променем, проходить площину й відлітає
        if (!typing && Input.GetKeyDown(KeyCode.P) && onPanel && pokeAnim < 0f) { pokeAnim = 0f; pokePoint = pp; }
        if (pokeAnim >= 0f)
        {
            pokeAnim += Time.deltaTime;
            float k = pokeAnim <= 0.5f ? pokeAnim / 0.5f : (1f - pokeAnim) / 0.5f;
            pokeTip.position = pokePoint + front * Mathf.Lerp(0.15f, -0.012f, Mathf.Clamp01(k));
            if (pokeAnim >= 1f) pokeAnim = -1f;
        }
        else
        {
            Transform h = rig.rightHandAnchor;
            pokeTip.position = h.position + h.forward * 0.07f; // кінчик вказівного пальця правої руки/контролера
        }

        Vector3 tp = pokeTip.position;
        float depth = Vector3.Dot(tp - pt.position, front);
        Selectable s = null;
        Vector3 lp = pt.InverseTransformPoint(tp);
        if (depth > -0.06f && depth < 0.04f && panel.canvasRect.rect.Contains(new Vector2(lp.x, lp.y))) s = Pick(tp);
        if (!pokeLatched && s != null && depth <= 0.004f)
        {
            pokeLatched = true;
            Debug.Log("Poke: дотик до " + s.name);
            Click(s, tp);
        }
        if (pokeLatched && depth > 0.03f) pokeLatched = false;
    }
}

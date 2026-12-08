using UnityEngine;
using Oculus.Interaction;

public class InfoHover : MonoBehaviour
{
    public GameObject card;
    IInteractableView[] views;

    void Start()
    {
        views = GetComponentsInChildren<IInteractableView>(true);
    }

    void Update()
    {
        bool on = false;
        foreach (var v in views)
        {
            if (v.State == InteractableState.Hover || v.State == InteractableState.Select) on = true;
        }
        if (card != null && card.activeSelf != on) card.SetActive(on);
    }
}

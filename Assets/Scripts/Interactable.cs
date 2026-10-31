using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Interactable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public static event Action<string> DescriptionRequested;
    public static event Action<Interactable> HoverStarted;
    public static event Action<Interactable> HoverEnded;

    [SerializeField] private string description = "An old clock. It stopped at 3:15.";

    private bool isHovered;

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        HoverStarted?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        HoverEnded?.Invoke(this);
    }

    private void OnDisable()
    {
        if (isHovered)
        {
            isHovered = false;
            HoverEnded?.Invoke(this);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        DescriptionRequested?.Invoke(description);
    }
}
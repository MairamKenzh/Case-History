using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Interactable : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
        public static event Action<string> DescriptionRequested;
        [SerializeField] private string description = "An old clock. It stopped at 3:15.";

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Hover: " + gameObject.name);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Exit: " + gameObject.name);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        DescriptionRequested?.Invoke(description);
    }
    
}
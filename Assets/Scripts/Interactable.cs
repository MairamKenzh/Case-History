using UnityEngine;
using UnityEngine.EventSystems;

public class Interactable : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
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
        Debug.Log(description);
    }
    
}
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Pickup : MonoBehaviour, IPointerClickHandler
{
    public static event Action<ItemData> PickedUp;

    [SerializeField] private ItemData item;

    public void OnPointerClick(PointerEventData eventData)
    {
        PickedUp?.Invoke(item);
        gameObject.SetActive(false);
    }
}
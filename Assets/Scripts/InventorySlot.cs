using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public static event Action<ItemData> Clicked;

    [SerializeField] private Image image;
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.4f);

    private ItemData item;

    public ItemData Item => item;

    public void Setup(ItemData newItem)
    {
        item = newItem;
        image.sprite = item.Icon;
        image.preserveAspect = true;
    }

    public void SetSelected(bool selected)
    {
        image.color = selected ? selectedColor : Color.white;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        
        Clicked?.Invoke(item);
        
    }
}
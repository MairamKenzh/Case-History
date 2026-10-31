using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static event Action<ItemData> ItemAdded;
    public static event Action<ItemData> SelectionChanged;

    private readonly List<ItemData> items = new List<ItemData>();
    private ItemData selectedItem;

    private void OnEnable()
    {
        Pickup.PickedUp += Add;
        InventorySlot.Clicked += Select;
    }

    private void OnDisable()
    {
        Pickup.PickedUp -= Add;
        InventorySlot.Clicked -= Select;
    }

    private void Add(ItemData item)
    {
        if (items.Contains(item))
        {
            return;
        }

        items.Add(item);
        Debug.Log("Picked up: " + item.DisplayName);
        ItemAdded?.Invoke(item);
    }

    private void Select(ItemData item)
    {
        if (selectedItem == item)
        {
            selectedItem = null;
        }
        else
        {
            selectedItem = item;
        }

        SelectionChanged?.Invoke(selectedItem);
    }
}
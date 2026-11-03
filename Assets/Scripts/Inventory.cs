using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static event Action<ItemData> ItemAdded;
    public static event Action<ItemData> SelectionChanged;
    public static event Action<ItemData> ItemRemoved;

    public static ItemData SelectedItem { get; private set; }

    private readonly List<ItemData> items = new List<ItemData>();

    private void OnEnable()
    {
        Pickup.PickedUp += Add;
        InventorySlot.Clicked += Select;
        LockedDoor.ItemUsed += Remove;
    }

    private void OnDisable()
    {
        Pickup.PickedUp -= Add;
        InventorySlot.Clicked -= Select;
        LockedDoor.ItemUsed -= Remove;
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
        if (SelectedItem == item)
        {
            SelectedItem = null;
        }
        else
        {
            SelectedItem = item;
        }

        SelectionChanged?.Invoke(SelectedItem);
    }

    private void Remove(ItemData item)
    {
        items.Remove(item);
        ItemRemoved?.Invoke(item);

        if (SelectedItem == item)
        {
            SelectedItem = null;
            SelectionChanged?.Invoke(null);
        }
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static event Action<ItemData> ItemAdded;

    private readonly List<ItemData> items = new List<ItemData>();

    private void OnEnable()
    {
        Pickup.PickedUp += Add;
    }

    private void OnDisable()
    {
        Pickup.PickedUp -= Add;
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
}
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlot slotPrefab;

    private readonly List<InventorySlot> slots = new List<InventorySlot>();

    private void OnEnable()
    {
        Inventory.ItemAdded += AddSlot;
        Inventory.SelectionChanged += UpdateSelection;
    }

    private void OnDisable()
    {
        Inventory.ItemAdded -= AddSlot;
        Inventory.SelectionChanged -= UpdateSelection;
    }

    private void AddSlot(ItemData item)
    {
        InventorySlot slot = Instantiate(slotPrefab, slotContainer);
        slot.Setup(item);
        slots.Add(slot);
    }

    private void UpdateSelection(ItemData selected)
    {
        foreach (InventorySlot slot in slots)
        {
            slot.SetSelected(slot.Item == selected);
        }
    }
}
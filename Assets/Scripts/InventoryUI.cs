using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform slotContainer;
    [SerializeField] private Image slotPrefab;

    private void OnEnable()
    {
        Inventory.ItemAdded += AddSlot;
    }

    private void OnDisable()
    {
        Inventory.ItemAdded -= AddSlot;
    }

    private void AddSlot(ItemData item)
    {
        Image slot = Instantiate(slotPrefab, slotContainer);
        slot.sprite = item.Icon;
        slot.preserveAspect = true;
    }
}
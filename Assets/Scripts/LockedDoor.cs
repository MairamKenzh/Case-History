using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LockedDoor : MonoBehaviour, IPointerClickHandler
{
    public static event Action<string> MessageRequested;
    public static event Action<ItemData> ItemUsed;

    [SerializeField] private ItemData requiredItem;

    private bool isOpen;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isOpen)
        {
            MessageRequested?.Invoke("The door is open.");
        }
        else if (Inventory.SelectedItem == requiredItem)
        {
            isOpen = true;
            MessageRequested?.Invoke("The key fits. The door opens.");
            ItemUsed?.Invoke(requiredItem);
        }
        else
        {
            MessageRequested?.Invoke("It's locked.");
        }
    }
}

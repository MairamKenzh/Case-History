using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class IntroCard : MonoBehaviour, IPointerClickHandler
{
    public static event Action Closed;

    [SerializeField] private GameObject panel;

    public void Show()
    {
        panel.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!panel.activeSelf) return;
        panel.SetActive(false);
        Closed?.Invoke();
    }
}
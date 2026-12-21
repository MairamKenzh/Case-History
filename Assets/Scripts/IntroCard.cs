using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class IntroCard : MonoBehaviour, IPointerClickHandler
{
    public static event Action Closed;

    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup group;   // прозрачность всего IntroCard
    [SerializeField] private RectTransform card;  // сама карточка
    [SerializeField] private CanvasGroup hint;    // надпись снизу
    [SerializeField] private float fadeTime = 1.2f;

    private bool canClose;

    public void Show()
    {
        panel.SetActive(true);
        StartCoroutine(Appear());
    }

    private IEnumerator Appear()
    {
        canClose = false;
        hint.alpha = 0;
        float t = 0;
        while (t < 1)
        {
            t += Time.unscaledDeltaTime / fadeTime;
            float e = Mathf.SmoothStep(0, 1, t);
            group.alpha = e;
            card.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, e);
            yield return null;
        }
        canClose = true;
        while (canClose)
        {
            hint.alpha = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f);
            yield return null;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!canClose) return;
        canClose = false;
        StopAllCoroutines();
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        float t = 0;
        while (t < 1)
        {
            t += Time.unscaledDeltaTime / 0.6f;
            group.alpha = 1 - t;
            yield return null;
        }
        panel.SetActive(false);
        Closed?.Invoke();
    }
}
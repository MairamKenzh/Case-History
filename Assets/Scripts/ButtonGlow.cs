using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonGlow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image glow;
    [SerializeField] private float speed = 6f;
    private float target;

    private void Start() { SetAlpha(0); }
    public void OnPointerEnter(PointerEventData e) { target = 1; }
    public void OnPointerExit(PointerEventData e) { target = 0; }

    private void Update()
    {
        float a = Mathf.MoveTowards(glow.color.a, target, speed * Time.unscaledDeltaTime);
        SetAlpha(a);
    }

    private void SetAlpha(float a)
    {
        Color c = glow.color; c.a = a; glow.color = c;
    }
}
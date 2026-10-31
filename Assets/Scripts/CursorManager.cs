using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D lookCursor;
    [SerializeField] private Vector2 lookHotspot = new Vector2(12, 12);

    private void OnEnable()
    {
        Interactable.HoverStarted += OnHoverStarted;
        Interactable.HoverEnded += OnHoverEnded;
    }

    private void OnDisable()
    {
        Interactable.HoverStarted -= OnHoverStarted;
        Interactable.HoverEnded -= OnHoverEnded;
    }

    private void OnHoverStarted(Interactable target)
    {
        Cursor.SetCursor(lookCursor, lookHotspot, CursorMode.Auto);
    }

    private void OnHoverEnded(Interactable target)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
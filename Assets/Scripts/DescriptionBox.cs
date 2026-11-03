using TMPro;
using UnityEngine;

public class DescriptionBox : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float showDuration = 3f;

    private float hideTime;

    private void OnEnable()
    {
        Interactable.DescriptionRequested += Show;
         LockedDoor.MessageRequested += Show;
    }

    private void OnDisable()
    {
        Interactable.DescriptionRequested -= Show;
        LockedDoor.MessageRequested -= Show;
    }

    private void Start()
    {
        text.text = "";
    }

    private void Update()
    {
        if (text.text != "" && Time.time >= hideTime)
        {
            text.text = "";
        }
    }

    private void Show(string message)
    {
        text.text = message;
        hideTime = Time.time + showDuration;
    }
}
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour, IPointerClickHandler
{
    public static event Action Finished;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text lineText;

    private DialogueData current;
    private int index;

    public void Open(DialogueData dialogue)
    {
        current = dialogue;
        index = 0;
        panel.SetActive(true);
        ShowLine();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (current == null) return;

        index++;
        if (index < current.Lines.Length)
        {
            ShowLine();
        }
        else
        {
            current = null;
            panel.SetActive(false);
            Finished?.Invoke();
        }
    }

    private void ShowLine()
    {
        DialogueData.Line line = current.Lines[index];
        nameText.text = line.speaker;
        lineText.text = line.text;
        portrait.sprite = line.portrait;
        portrait.gameObject.SetActive(line.portrait != null);
    }
}
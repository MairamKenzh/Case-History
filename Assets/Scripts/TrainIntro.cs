using System.Collections;
using TMPro;
using UnityEngine;

public class TrainIntro : MonoBehaviour
{
    [SerializeField] private DifficultyPanel difficultyPanel;
    [SerializeField] private IntroCard introCard;
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private DialogueData startDialogue;
    [SerializeField] private TMP_Text objectiveText;

    private bool chosen;
    private bool introClosed;
    private bool dialogueDone;

    private void OnEnable()
    {
        DifficultyPanel.Chosen += OnChosen;
        IntroCard.Closed += OnIntroClosed;
        DialogueBox.Finished += OnDialogueDone;
    }

    private void OnDisable()
    {
        DifficultyPanel.Chosen -= OnChosen;
        IntroCard.Closed -= OnIntroClosed;
        DialogueBox.Finished -= OnDialogueDone;
    }

    private void OnChosen() { chosen = true; }
    private void OnIntroClosed() { introClosed = true; }
    private void OnDialogueDone() { dialogueDone = true; }

    private IEnumerator Start()
    {
        if (objectiveText != null) objectiveText.text = "";

        difficultyPanel.Show();
        yield return new WaitUntil(() => chosen);

        introCard.Show();
        yield return new WaitUntil(() => introClosed);

        if (dialogueBox != null && startDialogue != null)
        {
            dialogueBox.Open(startDialogue);
            yield return new WaitUntil(() => dialogueDone);
        }

        if (objectiveText != null) objectiveText.text = "Максат: күндөлүктү табуу";
    }
}
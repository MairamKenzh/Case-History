using System;
using UnityEngine;

public class DifficultyPanel : MonoBehaviour
{
    public static event Action Chosen;

    [SerializeField] private GameObject panel;

    public void Show()
    {
        panel.SetActive(true);
    }

    public void ChooseNovice() { Choose(Difficulty.Novice); }
    public void ChooseDetective() { Choose(Difficulty.Detective); }
    public void ChooseExpert() { Choose(Difficulty.Expert); }

    public void SetTutorial(bool on)
    {
        GameSettings.TutorialOn = on;
    }

    private void Choose(Difficulty difficulty)
    {
        GameSettings.Current = difficulty;
        panel.SetActive(false);
        Chosen?.Invoke();
    }
}
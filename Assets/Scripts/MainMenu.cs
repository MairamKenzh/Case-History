using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstScene = "Train";
    [SerializeField] private GameObject settingsPanel;

    public void NewGame()
{
    if (SceneFader.Instance != null) SceneFader.Instance.LoadScene(firstScene);
    else SceneManager.LoadScene(firstScene);
}

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
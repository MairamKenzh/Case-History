using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private float duration = 0.8f;

    private void Awake() { Instance = this; }

    private IEnumerator Start()
    {
        fade.blocksRaycasts = true;
        yield return Fade(1, 0);          // сцена проявляется из чёрного
        fade.blocksRaycasts = false;
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        fade.blocksRaycasts = true;
        yield return Fade(0, 1);          // экран уходит в чёрное
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        fade.alpha = to;
    }
}
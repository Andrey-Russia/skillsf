using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Panel : MonoBehaviour
{
    public Image fadePanel;
    public Button button;
    private float fadeDuration = 2f;


    void Start()
    {
        if (fadePanel != null && button != null)
        fadePanel.color = Color.clear;
        button.image.color = Color.white;
    }

    public void LoadNextScene(string sceneName)
    {
        StartCoroutine(FadeToBlack(sceneName));
    }

    IEnumerator FadeToBlack(string nextScene)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            float panelalpha = Mathf.Lerp(0, 1, elapsedTime / fadeDuration);
            float buttonalpha = Mathf.Lerp(1, 0, elapsedTime / fadeDuration);

            fadePanel.color = new Color(fadePanel.color.r, fadePanel.color.g, fadePanel.color.b, panelalpha);
            button.image.color = new Color(button.image.color.r, button.image.color.g, button.image.color.b, buttonalpha);
            yield return null;
            elapsedTime += Time.deltaTime;
        }
        SceneManager.LoadScene(nextScene); 
    }
}

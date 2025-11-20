using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    public string targetSceneName;

    public void LoadTargetScene()
    {
        Debug.Log($"Переходим на сцену '{targetSceneName}'");
        SceneManager.LoadScene(targetSceneName);
    }
}

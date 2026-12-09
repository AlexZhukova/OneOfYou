using UnityEngine;

public class DelayedSceneLoader : MonoBehaviour
{
    public string sceneName;
    public float delay;
    public void StartTiming()
    {
        Invoke(nameof(LoadScene), delay);
    }
    public void LoadScene()
    {


            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);

    }
}

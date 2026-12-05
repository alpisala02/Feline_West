using UnityEngine;
using UnityEngine.SceneManagement;

public class goNextScript : MonoBehaviour
{
    [SerializeField] AudioClip musicClip;

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(musicClip);
        }
    }

    public void GoNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
    }

    public void quitgame()
    {
        Application.Quit();
    }
}

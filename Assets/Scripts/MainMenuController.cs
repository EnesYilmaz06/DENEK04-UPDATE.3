using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private bool changingScene;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void PlayGame()
    {
        if (changingScene) return;
        changingScene = true;
        GameAudio.Instance.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        if (changingScene) return;
        changingScene = true;
        StartCoroutine(QuitAfterClick());
    }

    private IEnumerator QuitAfterClick()
    {
        GameAudio.Instance.PlayClick();
        yield return new WaitForSecondsRealtime(0.15f);
        Application.Quit();
        changingScene = false;
    }
}

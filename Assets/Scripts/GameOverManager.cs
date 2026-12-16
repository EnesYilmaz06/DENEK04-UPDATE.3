using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    private bool restarting;

    // Sahnedeki mevcut buton bu metoda baglidir; adi korunmustur.
    public void RestartGame()
    {
        if (restarting) return;
        restarting = true;
        GameAudio.Instance.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // Yeni sahnedeki PlayerController.Awake: can=3, hasar korumasi sifir.
    }
}

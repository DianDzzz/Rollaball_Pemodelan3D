using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    // Optional: text that shows the all-time high score on the menu.
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        if (highScoreText != null)
            highScoreText.text = HighScoreManager.HighScoreLabel();
    }

    // Hooked to the Play button.
    public void PlayGame()
    {
        SceneManager.LoadScene("Minigame");
    }

    // Hooked to the Quit button.
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

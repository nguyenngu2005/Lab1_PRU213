using TMPro;
using UnityEngine;

/// <summary>
/// Displays the final score and handles the end-game navigation buttons.
/// </summary>
public class EndGameManager : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI finalScoreText;

    private void Start()
    {
        int score = PlayerPrefs.GetInt("PlayerScore", 0);

        if (finalScoreText != null)
        {
            finalScoreText.text = "Your Score: " + score;
        }
    }

    public void PlayAgain()
    {
        SceneTransitionManager.LoadScene("Gameplay");
    }

    public void GoToHome()
    {
        SceneTransitionManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

using UnityEngine;

/// <summary>
/// Handles the main menu buttons and instructions panel for the Space Explorer lab.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject instructionsPanel;

    public void PlayGame()
    {
        SceneTransitionManager.LoadScene("Gameplay");
    }

    public void ShowInstructions()
    {
        SetInstructionsVisible(true);
    }

    public void HideInstructions()
    {
        SetInstructionsVisible(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetInstructionsVisible(bool isVisible)
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(isVisible);
        }
    }
}

using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Tracks score during gameplay and sends the final score to the end-game scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI heatText;

    private int score;
    private float elapsedTime;
    private bool gameEnded;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        score = 0;
        elapsedTime = 0f;
        UpdateScoreUI();
        UpdateTimerUI();
        UpdateHeatUI(0f, false);
    }

    private void Update()
    {
        if (gameEnded)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        UpdateScoreUI();
    }

    public void SubtractScore(int amount)
    {
        score = Mathf.Max(0, score - amount);
        UpdateScoreUI();
    }

    public void GameOver()
    {
        GameOver(Vector3.zero);
    }

    public void GameOver(Vector3 effectPosition)
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        PlayerPrefs.SetInt("PlayerScore", score);
        PlayerPrefs.Save();
        SoundManager.PlayGameOver();
        GameEffects.SpawnGameOverBurst(effectPosition);
        StartCoroutine(LoadEndGameAfterDelay());
    }

    private IEnumerator LoadEndGameAfterDelay()
    {
        yield return new WaitForSeconds(0.55f);
        SceneTransitionManager.LoadScene("EndGame");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
        {
            return;
        }

        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }

    public void UpdateHeatUI(float heat, bool isOverheated)
    {
        if (heatText == null)
        {
            return;
        }

        int heatPercent = Mathf.RoundToInt(heat * 100f);
        heatText.text = isOverheated ? $"OVERHEAT {heatPercent}%" : $"Heat: {heatPercent}%";
        heatText.color = isOverheated
            ? new Color(1f, 0.38f, 0.08f, 1f)
            : new Color(0.78f, 0.95f, 1f, 1f);
    }
}

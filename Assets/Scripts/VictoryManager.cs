using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Управление экраном победы
/// </summary>
public class VictoryManager : MonoBehaviour
{
    public static VictoryManager Instance { get; private set; }

    [Header("UI Elements")]
    public GameObject victoryPanel;
    public Text congratsText;
    public Text modeCompletedText;
    public Text finalScoreText;
    public Text finalLevelText;
    public Text finalLinesText;
    public Text timeText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
            
            // Обновляем текст
            if (congratsText != null)
            {
                congratsText.text = "VICTORY!";
            }

            if (modeCompletedText != null && GameModeManager.Instance != null)
            {
                string modeName = GameModeManager.Instance.GetCurrentModeName();
                modeCompletedText.text = $"{modeName} Mode Completed!";
            }

            // Отображаем статистику
            if (ScoreManager.Instance != null)
            {
                if (finalScoreText != null)
                {
                    finalScoreText.text = "Score: " + ScoreManager.Instance.GetScore().ToString();
                }

                if (finalLevelText != null)
                {
                    finalLevelText.text = "Level: " + ScoreManager.Instance.GetLevel().ToString();
                }

                if (finalLinesText != null)
                {
                    finalLinesText.text = "Lines: " + ScoreManager.Instance.GetLines().ToString();
                }
            }
        }
    }

    public void ContinuePlaying()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        
        // Переключаем на бесконечный режим
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.SetGameMode(GameModeManager.GameMode.Endless);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}

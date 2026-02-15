using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text finalLinesText;
    public Text finalLevelText;
    public Text highScoreText;
    public Text newRecordText;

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
        // Скрываем панель Game Over при старте
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            // Останавливаем игру
            Time.timeScale = 0f;
            
            // Отображаем результаты
            if (ScoreManager.Instance != null)
            {
                int score = ScoreManager.Instance.GetScore();
                int highScore = ScoreManager.Instance.GetHighScore();
                
                if (finalScoreText != null)
                    finalScoreText.text = "Score: " + score.ToString();
                
                if (finalLinesText != null)
                    finalLinesText.text = "Lines: " + ScoreManager.Instance.GetLevel().ToString();
                
                if (finalLevelText != null)
                    finalLevelText.text = "Level: " + ScoreManager.Instance.GetLevel().ToString();
                
                if (highScoreText != null)
                    highScoreText.text = "High Score: " + highScore.ToString();
                
                // Показываем "NEW RECORD!" если побит рекорд
                if (newRecordText != null)
                {
                    newRecordText.gameObject.SetActive(score >= highScore && score > 0);
                }
            }
        }
    }

    public void RestartGame()
    {
        // Возобновляем время
        Time.timeScale = 1f;
        
        // Перезагружаем текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMainMenu()
    {
        // Возобновляем время
        Time.timeScale = 1f;
        
        // Загружаем главное меню (Index 0)
        SceneManager.LoadScene(0);
    }
}

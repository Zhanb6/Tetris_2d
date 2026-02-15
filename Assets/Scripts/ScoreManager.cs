using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public Text scoreText;
    public Text linesText;
    public Text levelText;
    public Text highScoreText;

    private int score = 0;
    private int lines = 0;
    private int level = 1;
    private int highScore = 0;

    // Очки за линии
    private readonly int[] lineScores = { 0, 100, 300, 500, 800 }; // 0, 1, 2, 3, 4 линии
    
    private const string HIGH_SCORE_KEY = "HighScore";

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
        
        // Загружаем рекорд из сохранения
        LoadHighScore();
    }

    private void Start()
    {
        // Сбрасываем счет при начале новой игры
        ResetScore();
        UpdateUI();
    }
    
    private void OnEnable()
    {
        // Обновляем UI при включении объекта
        UpdateUI();
    }

    public void AddScore(int linesCleared)
    {
        if (linesCleared > 0 && linesCleared <= 4)
        {
            score += lineScores[linesCleared] * level;
            lines += linesCleared;
            
            // Увеличиваем уровень каждые 10 линий
            level = (lines / 10) + 1;
            
            // Проверяем, побит ли рекорд
            CheckHighScore();
            
            UpdateUI();
            
            // Проверяем условия победы
            if (GameModeManager.Instance != null)
            {
                GameModeManager.Instance.CheckVictoryCondition();
            }
        }
    }

    public void AddPoints(int points)
    {
        score += points;
        CheckHighScore();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
        
        if (linesText != null)
            linesText.text = "Lines: " + lines.ToString();
        
        if (levelText != null)
            levelText.text = "Level: " + level.ToString();
        
        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + highScore.ToString();
        }
        else
        {
            Debug.LogWarning("ScoreManager: highScoreText reference is not assigned in Inspector!");
        }
    }

    private void CheckHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    public void ResetScore()
    {
        score = 0;
        lines = 0;
        level = 1;
        // НЕ сбрасываем highScore - он должен сохраняться между играми
        UpdateUI();
    }
    
    public void ResetHighScore()
    {
        highScore = 0;
        SaveHighScore();
        UpdateUI();
    }
    
    // Вызывается при каждом изменении для принудительного обновления
    public void ForceUpdateUI()
    {
        UpdateUI();
    }

    public int GetLevel()
    {
        return level;
    }
    
    public int GetScore()
    {
        return score;
    }
    
    public int GetLines()
    {
        return lines;
    }
    
    public int GetHighScore()
    {
        return highScore;
    }
}

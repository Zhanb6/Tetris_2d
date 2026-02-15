using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Управление игровыми режимами
/// </summary>
public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }

    public enum GameMode
    {
        Endless,        // Бесконечный режим (как сейчас)
        TargetLevel,    // Достичь определенного уровня
        TimeAttack,     // На время
        LineClear       // Очистить определенное количество линий
    }

    [Header("Настройки режима")]
    public GameMode currentMode = GameMode.Endless;
    public int targetLevel = 10;           // Целевой уровень для победы
    public int targetLines = 50;           // Целевое количество линий
    public float targetTime = 180f;        // Время в секундах (3 минуты)

    [Header("UI")]
    public Text modeText;
    public Text goalText;
    public GameObject victoryPanel;

    private float elapsedTime = 0f;
    private bool gameEnded = false;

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
        // Загружаем настройки режима из PlayerPrefs
        LoadGameModeSettings();
        
        UpdateModeUI();
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void LoadGameModeSettings()
    {
        // Загружаем выбранный режим из главного меню
        if (PlayerPrefs.HasKey("GameMode"))
        {
            currentMode = (GameMode)PlayerPrefs.GetInt("GameMode");
        }

        if (PlayerPrefs.HasKey("TargetLevel"))
        {
            targetLevel = PlayerPrefs.GetInt("TargetLevel");
        }

        if (PlayerPrefs.HasKey("TargetLines"))
        {
            targetLines = PlayerPrefs.GetInt("TargetLines");
        }

        if (PlayerPrefs.HasKey("TargetTime"))
        {
            targetTime = PlayerPrefs.GetFloat("TargetTime");
        }

        Debug.Log($"Game Mode: {currentMode}, Target Level: {targetLevel}, Target Lines: {targetLines}, Target Time: {targetTime}");
    }

    private void Update()
    {
        if (gameEnded) return;

        // Для режима TimeAttack считаем время
        if (currentMode == GameMode.TimeAttack)
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= targetTime)
            {
                GameLost();
            }
            UpdateGoalUI();
        }
    }

    public void SetGameMode(GameMode mode)
    {
        currentMode = mode;
        UpdateModeUI();
    }

    public void SetTargetLevel(int level)
    {
        targetLevel = level;
        UpdateGoalUI();
    }

    public void SetTargetLines(int lines)
    {
        targetLines = lines;
        UpdateGoalUI();
    }

    public void SetTargetTime(float time)
    {
        targetTime = time;
        UpdateGoalUI();
    }

    private void UpdateModeUI()
    {
        if (modeText != null)
        {
            switch (currentMode)
            {
                case GameMode.Endless:
                    modeText.text = "Mode: Endless";
                    break;
                case GameMode.TargetLevel:
                    modeText.text = "Mode: Target Level";
                    break;
                case GameMode.TimeAttack:
                    modeText.text = "Mode: Time Attack";
                    break;
                case GameMode.LineClear:
                    modeText.text = "Mode: Line Clear";
                    break;
            }
        }
        UpdateGoalUI();
    }

    private void UpdateGoalUI()
    {
        if (goalText == null) return;

        switch (currentMode)
        {
            case GameMode.Endless:
                goalText.text = "Goal: Survive!";
                break;
            case GameMode.TargetLevel:
                int currentLevel = ScoreManager.Instance != null ? ScoreManager.Instance.GetLevel() : 1;
                goalText.text = $"Goal: Level {currentLevel}/{targetLevel}";
                break;
            case GameMode.TimeAttack:
                float remainingTime = targetTime - elapsedTime;
                int minutes = Mathf.FloorToInt(remainingTime / 60f);
                int seconds = Mathf.FloorToInt(remainingTime % 60f);
                goalText.text = $"Time: {minutes:00}:{seconds:00}";
                break;
            case GameMode.LineClear:
                int currentLines = ScoreManager.Instance != null ? ScoreManager.Instance.GetLines() : 0;
                goalText.text = $"Goal: {currentLines}/{targetLines} Lines";
                break;
        }
    }

    /// <summary>
    /// Проверка условий победы после каждого действия
    /// </summary>
    public void CheckVictoryCondition()
    {
        if (gameEnded) return;

        if (ScoreManager.Instance == null) return;

        bool victory = false;

        switch (currentMode)
        {
            case GameMode.Endless:
                // В бесконечном режиме нет победы
                break;

            case GameMode.TargetLevel:
                if (ScoreManager.Instance.GetLevel() >= targetLevel)
                {
                    victory = true;
                }
                break;

            case GameMode.TimeAttack:
                // Победа - дожить до конца времени
                // Проигрыш обрабатывается в Update
                break;

            case GameMode.LineClear:
                if (ScoreManager.Instance.GetLines() >= targetLines)
                {
                    victory = true;
                }
                break;
        }

        if (victory)
        {
            ShowVictory();
        }

        UpdateGoalUI();
    }

    private void ShowVictory()
    {
        gameEnded = true;
        Time.timeScale = 0f; // Останавливаем игру

        // Показываем экран победы через VictoryManager
        if (VictoryManager.Instance != null)
        {
            VictoryManager.Instance.ShowVictory();
        }
        else if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        // Звук победы
        if (AudioManager.Instance != null)
        {
            // Можно добавить специальный звук победы
        }

        // Camera shake для эффекта
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.ShakeMedium();
        }

        Debug.Log("VICTORY! Goal achieved!");
    }

    private void GameLost()
    {
        gameEnded = true;
        // Можно добавить отдельный экран проигрыша для режима TimeAttack
        Debug.Log("Time's up! Game Over!");
    }

    public bool IsGameEnded()
    {
        return gameEnded;
    }

    public string GetCurrentModeName()
    {
        return currentMode.ToString();
    }
}

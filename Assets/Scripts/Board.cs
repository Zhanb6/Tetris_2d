using UnityEngine;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Piece activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);
    public NextPieceDisplay nextPieceDisplay;

    public RectInt Bounds
    {
        get
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            return new RectInt(position, boardSize);
        }
    }

    private void Awake()
    {
        tilemap = GetComponentInChildren<Tilemap>();
        activePiece = GetComponentInChildren<Piece>();

        for (int i = 0; i < tetrominoes.Length; i++) {
            tetrominoes[i].Initialize();
        }
    }

    private void Start()
    {
        SpawnPiece();
    }

    public void SpawnPiece()
    {
        TetrominoData data;
        
        // Если есть система предпросмотра, используем следующую фигуру
        if (nextPieceDisplay != null && nextPieceDisplay.GetNextPiece().tile != null)
        {
            data = nextPieceDisplay.GetNextPiece();
        }
        else
        {
            int random = Random.Range(0, tetrominoes.Length);
            data = tetrominoes[random];
        }

        activePiece.Initialize(this, spawnPosition, data);

        if (IsValidPosition(activePiece, spawnPosition)) {
            Set(activePiece);
        } else {
            GameOver();
        }
        
        // Генерируем следующую фигуру для предпросмотра
        if (nextPieceDisplay != null)
        {
            int random = Random.Range(0, tetrominoes.Length);
            nextPieceDisplay.SetNextPiece(tetrominoes[random]);
        }
    }

    public void GameOver()
    {
        tilemap.ClearAllTiles();

        // Воспроизводим анимацию Game Over
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.PlayGameOverAnimation();
        }
        
        // Визуальный эффект Game Over (fade + flash)
        GameOverEffect gameOverEffect = FindObjectOfType<GameOverEffect>();
        if (gameOverEffect != null)
        {
            gameOverEffect.PlayGameOverSequence();
        }

        // Показываем экран Game Over
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.ShowGameOver();
        }

        // Звук проигрыша
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
        
        // Camera shake при Game Over
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.ShakeHeavy();
        }
    }

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, piece.data.tile);
        }
    }

    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, null);
        }
    }

    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        RectInt bounds = Bounds;

        // The position is only valid if every cell is valid
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;

            // An out of bounds tile is invalid
            if (!bounds.Contains((Vector2Int)tilePosition)) {
                return false;
            }

            // A tile already occupies the position, thus invalid
            if (tilemap.HasTile(tilePosition)) {
                return false;
            }
        }

        return true;
    }

    public void ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;
        int linesCleared = 0;

        // Clear from bottom to top
        while (row < bounds.yMax)
        {
            // Only advance to the next row if the current is not cleared
            // because the tiles above will fall down when a row is cleared
            if (IsLineFull(row)) {
                LineClear(row);
                linesCleared++;
            } else {
                row++;
            }
        }
        
        // Добавляем очки за очищенные линии
        if (linesCleared > 0)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(linesCleared);
            
            // Звук очистки линии (только один раз за ход, даже если удалилось 4 линии)
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayClearLine();
            
            // Camera shake эффект (интенсивность зависит от количества линий)
            if (CameraShake.Instance != null)
            {
                if (linesCleared >= 4)
                    CameraShake.Instance.ShakeHeavy();
                else if (linesCleared >= 2)
                    CameraShake.Instance.ShakeMedium();
                else
                    CameraShake.Instance.ShakeLight();
            }
        }
    }

    public bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;

        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);

            // The line is not full if a tile is missing
            if (!tilemap.HasTile(position)) {
                return false;
            }
        }

        return true;
    }

    public void LineClear(int row)
    {
        RectInt bounds = Bounds;

        // Создаём частицы перед очисткой линии
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            TileBase tile = tilemap.GetTile(position);
            
            // Спавним физические частицы
            if (EffectsManager.Instance != null && tile != null)
            {
                EffectsManager.Instance.SpawnLineClearParticles(position, tile as UnityEngine.Tilemaps.Tile);
            }
        }
        
        // Воспроизводим анимацию очистки линии
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.PlayLineClearAnimation();
        }

        // Clear all tiles in the row
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            tilemap.SetTile(position, null);
        }

        // Shift every row above down one
        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            row++;
        }
    }

}

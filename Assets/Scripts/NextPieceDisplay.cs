using UnityEngine;
using UnityEngine.Tilemaps;

public class NextPieceDisplay : MonoBehaviour
{
    public Tilemap previewTilemap;
    public Board mainBoard;
    
    private TetrominoData nextPieceData;
    private Vector3Int[] cells;

    private void Awake()
    {
        cells = new Vector3Int[4];
    }

    public void SetNextPiece(TetrominoData data)
    {
        nextPieceData = data;
        DrawNextPiece();
    }

    private void DrawNextPiece()
    {
        // Очищаем предыдущую фигуру
        previewTilemap.ClearAllTiles();

        if (nextPieceData.tile == null) return;

        // Рисуем новую фигуру в центре preview области
        Vector3Int centerOffset = new Vector3Int(-1, 0, 0);

        for (int i = 0; i < nextPieceData.cells.Length; i++)
        {
            Vector3Int tilePosition = (Vector3Int)nextPieceData.cells[i] + centerOffset;
            previewTilemap.SetTile(tilePosition, nextPieceData.tile);
        }
    }

    public TetrominoData GetNextPiece()
    {
        return nextPieceData;
    }
}

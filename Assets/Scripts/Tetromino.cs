using UnityEngine;
using UnityEngine.Tilemaps;

public enum Tetromino
{
    I, J, L, O, S, T, Z
}

[System.Serializable]
public struct TetrominoData
{
    public Tile tile;
    public Tetromino type;

    public Vector2Int[] cells { get; private set;} // Position on the grid
    public Vector2Int[,] wallKicks { get; private set; } // Wall kick data

    public void initialize()
    {
        this.cells = Data.Cells[type];
        this.wallKicks = Data.WallKicks[type];
    }
}

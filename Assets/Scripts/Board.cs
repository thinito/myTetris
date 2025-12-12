using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using static UnityEngine.Rendering.DebugUI.Table;


public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Piece currentPiece { get; private set; }
    public int nextPieceIndex;
    public TetrominoData[] tetrominoes;

    private Vector3Int spawnPosition = new Vector3Int(0,7);
    private Vector3Int nxtPieceSpawnPosition = new Vector3Int(10,-7);
    public Vector2Int boardSize;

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
        currentPiece = GetComponentInChildren<Piece>();
        if (tilemap == null)
        {
            Debug.LogError("Tilemap not found in children.");
        }
        for (int i = 0; i< tetrominoes.Length; i++)
        {
            tetrominoes[i].initialize();
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.nextPieceIndex = Random.Range(0, tetrominoes.Length);
        var tetromino = tetrominoes[nextPieceIndex];
        Piece nextPiece = new Piece();
        nextPiece.Initialize(this, this.nxtPieceSpawnPosition, tetromino);

/*        for (int i = 0; i < tetromino.cells.Length; i++)
        {
            nextPiece.cells[i] = (Vector3Int)tetromino.cells[i];
        }*/


        int rng1 = Random.Range(0, tetrominoes.Length);
        this.currentPiece.Initialize(this, this.spawnPosition, tetrominoes[rng1]);
        Set(currentPiece);
        Set(nextPiece);
    }


    public void GeneratePiece()
    {
        currentPiece.Initialize(this, this.spawnPosition, tetrominoes[nextPieceIndex]);
        if (IsValidPosition(currentPiece, spawnPosition))
        {
            UpdateNextPiece();
            Set(currentPiece);
        }
        else
        {
            Debug.Log("Game Over");
            SceneManager.LoadScene(0);
        }
    }

    public void UpdateNextPiece()
    {
        Piece piece = new Piece();
        piece.Initialize(this, this.nxtPieceSpawnPosition, tetrominoes[nextPieceIndex]);
        Clear(piece);

        int rgn = Random.Range(0, tetrominoes.Length);
        nextPieceIndex = rgn;
        piece.Initialize(this, this.nxtPieceSpawnPosition, tetrominoes[nextPieceIndex]);
        Set(piece);

        var tetromino = tetrominoes[nextPieceIndex];
        Piece nextPiece = new Piece();
        nextPiece.Initialize(this, this.nxtPieceSpawnPosition, tetromino);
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
            this.tilemap.SetTile(tilePosition, null);
        }
        Debug.Log("Cleared piece from board");
    }

    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;
            if (!IsWithinBounds(tilePosition))
            {
                return false;
            }
            if (tilemap.HasTile(tilePosition))
            {
                return false;
            }
        }
        return true;
    }
    public bool IsWithinBounds(Vector3Int position)
    {
        return position.x >= -boardSize.x / 2 && position.x < boardSize.x / 2 &&
               position.y >= -boardSize.y / 2 && position.y < boardSize.y / 2;
    }

    public void ClearLines()
    {
        RectInt bounds = Bounds;
        int y = bounds.yMin;
        int countLines = 0;
        while (y  < bounds.yMax)
        {
            if (IsLineFull(y))
            {
                ClearLine(y);
                ShiftLinesDown(y);
                y--; // Recheck the same line after shifting
                countLines++;
            } else {
                y++;
            }
        }
        if (countLines > 0)
            ScoreManager.instance.AddScore(countLines);
    }

    public bool IsLineFull(int y)
    {
        RectInt bounds = Bounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            if (!tilemap.HasTile(new Vector3Int(x, y, 0)))
            {
                return false;
            }
        }
        return true;
    }
    public void ClearLine(int y)
    {
        RectInt bounds = Bounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            tilemap.SetTile(new Vector3Int(x, y, 0), null);
        }
    }

    public void ShiftLinesDown(int y)
    {
        RectInt bounds = Bounds;

        // Shift every row above down one
        while (y < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, y + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, y, 0);
                tilemap.SetTile(position, above);
            }

            y++;
        }
    }
}
    
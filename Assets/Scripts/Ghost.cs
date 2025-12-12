using UnityEngine;
using UnityEngine.Tilemaps;

public class Ghost : MonoBehaviour
{
    public Tile tile;
    public Board board;
    public Piece piece;
    public Tilemap tilemap { get; private set; }
    public Vector3Int[] cells { get; private set; }
    public Vector3Int position { get; private set; }


    private void Awake()
    {
         this.tilemap = GetComponentInChildren<Tilemap>();
        this.cells = new Vector3Int[4];
    }

    private void LateUpdate()
    {
        ClearGhost();
        CopyGhost();
        DropGhost();
        SetGhost();
    }
    public void ClearGhost()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int tilePosition = cells[i] + position;
            tilemap.SetTile(tilePosition, null);
        }
    }

    public void CopyGhost()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cells[i] = piece.cells[i];
        }
    }

    public void SetGhost()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int tilePosition = cells[i] + position;
            this.tilemap.SetTile(tilePosition, this.tile);
        }
    }

    public void DropGhost()
    {
        Vector3Int position = piece.position;

        int current = position.y;
        int bottom = -board.boardSize.y / 2 - 1;

        board.Clear(piece);

        for (int row = current; row >= bottom; row--)
        {
            position.y = row;

            if (board.IsValidPosition(piece, position))
            {
                this.position = position;
            }
            else
            {
                break;
            }
        }

        board.Set(piece);
    }

}

using UnityEditor.Tilemaps;
using UnityEngine;

public class PieceView
{
    GameObject cellPrefab;
    GameObject[] cellObjects = new GameObject[4];
    GameObject[] ghostObjects = new GameObject[4];
    Transform parent;

    public PieceView(GameObject cellPrefab, Transform parent)
    {
        this.parent = parent;
        this.cellPrefab = cellPrefab;
    }

    public void spawn(int pieceIndex)
    {
        for(int i = 0; i < 4; i++)
        {
            GameObject obj = Object.Instantiate(cellPrefab, parent);
            obj.GetComponent<SpriteRenderer>().color = TetrominoData.colors[pieceIndex];
            cellObjects[i] = obj;

            GameObject ghost = Object.Instantiate(cellPrefab, parent);
            SpriteRenderer gsr = ghost.GetComponent<SpriteRenderer>();
            Color ghostColor = TetrominoData.colors[pieceIndex];
            ghostColor.a = 0.25f;
            gsr.color = ghostColor;
            ghostObjects[i] = ghost;
        }
    }

    public void UpdateVisual(Vector2Int[] cells, Vector2Int[] ghostCells)
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cellObjects[i].transform.position = new Vector3(cells[i].x, cells[i].y, -0.1f);
            ghostObjects[i].transform.position = new Vector3(ghostCells[i].x, ghostCells[i].y, -0.1f);
        }
    }

    public void Clear()
    {
        for(int i = 0; i < 4; i++)
        {
            if(cellObjects[i] != null) Object.Destroy(cellObjects[i]);
            if(ghostObjects[i] != null) Object.Destroy(ghostObjects[i]);
        }
    }
}

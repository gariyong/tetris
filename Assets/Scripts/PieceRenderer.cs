using UnityEngine;

public class PieceRenderer : MonoBehaviour
{
    public static void Draw(GameObject[] cells, int pieceIndex, Vector2Int slotBase)
    {
        for(int i = 0; i < 4; i++)
        {
            Vector2Int pos = TetrominoData.Shapes[pieceIndex, 0, i] + slotBase;
            cells[i].transform.localPosition = new Vector3(pos.x, pos.y, -0.1f);
            cells[i].GetComponent<SpriteRenderer>().color = TetrominoData.colors[pieceIndex];
            cells[i].SetActive(true);
        }
    }

    public static void Hide(GameObject[] cells)
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cells[i].SetActive(false);
        }
    }
}

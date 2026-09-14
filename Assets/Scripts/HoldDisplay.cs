using UnityEngine;

public class HoldDisplay : MonoBehaviour
{
    public GameObject cellPrefab;
    private GameObject[] cellObjects = new GameObject[4];
    private int lastShown = -2;
    
    void Start()
    {
        for(int i = 0; i < 4; i++)
        {
            cellObjects[i] = Instantiate(cellPrefab, transform);
            cellObjects[i].SetActive(false);
        }
    }

    void Update()
    {
        int heldIndex = Piece.Instance.HeldPieceIndex;
        if(heldIndex == lastShown)
        {
            return;
        }

        if(heldIndex == -1)
        {
            for(int i = 0; i < 4; i++)
            {
                cellObjects[i].SetActive(false);
            }

            return;
        }

        Vector2Int slotBase = new Vector2Int(-4, Board.height - 3);
        for(int i = 0; i < 4; i++)
        {
            Vector2Int pos = TetrominoData.Shapes[heldIndex, i] + slotBase;
            cellObjects[i].transform.localPosition = new Vector3(pos.x, pos.y, -0.1f);
            cellObjects[i].GetComponent<SpriteRenderer>().color = TetrominoData.colors[heldIndex];
            cellObjects[i].SetActive(true);
        }
    }
}

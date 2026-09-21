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

        lastShown = heldIndex;
        if(heldIndex == -1)
        {
            PieceRenderer.Hide(cellObjects);
            return;
        }

        Vector2Int slotBase = new Vector2Int(-4, Board.height - 3);
        PieceRenderer.Draw(cellObjects, heldIndex, slotBase);
    }
}

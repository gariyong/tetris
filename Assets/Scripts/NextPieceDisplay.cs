using UnityEngine;

public class NextPieceDisplay : MonoBehaviour
{
    public GameObject cellPrefab;
    public int previewCount = 3;

    private GameObject[][] previewObjects;
    private int[] lastShown;

    void Start()
    {
        previewObjects = new GameObject[previewCount][];
        lastShown = new int[previewCount];

        for(int slot = 0; slot < previewCount; slot++)
        {
            previewObjects[slot] = new GameObject[4];

            for(int i = 0; i < 4; i++)
            {
                previewObjects[slot][i] = Instantiate(cellPrefab, transform);
            }
            lastShown[slot] = -1;
        }
    }

    void Update()
    {
        for(int slot = 0; slot < previewCount; slot++)
        {
            int pieceIndex = PieceSpawner.Instance.PeekPieceIndex(slot);
            if(pieceIndex == lastShown[slot])
            {
                continue;
            }

            lastShown[slot] = pieceIndex;
            Vector2Int slotBase = new Vector2Int(Board.width + 2, Board.height - 3 - slot * 3);

            for(int i = 0; i < 4; i++)
            {
                Vector2Int pos = TetrominoData.Shapes[pieceIndex, i] + slotBase;
                previewObjects[slot][i].transform.localPosition = new Vector3(pos.x, pos.y, -0.1f);
                previewObjects[slot][i].GetComponent<SpriteRenderer>().color = TetrominoData.colors[pieceIndex];
            }
        }
    }
}

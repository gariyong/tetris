using System.Numerics;
using NUnit.Framework.Constraints;
using UnityEngine;

public class Piece : MonoBehaviour
{
    public GameObject cellPrefab;
    public Color[] piceColor =
    {
        Color.yellow
    };

    private GameObject[] cellObjects = new GameObject[4];
    private Vector2Int[] cells = new Vector2Int[4];
    private int currrentPieceIndex = 0;

    //tetrimino
    Vector2Int[,] tetrimino = new Vector2Int[,]
    {
        // O block
        {
        new Vector2Int(4, 18),
        new Vector2Int(5, 18),
        new Vector2Int(4, 19),
        new Vector2Int(5, 19)
        }
    };

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Move(Vector2Int.left);
        }else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Move(Vector2Int.right);
        }else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Move(Vector2Int.down);
        }
    }
    void SpawnPice()
    {   
        for(int i = 0; i < cells.Length; i++)
        {
            cells[i] = tetrimino[currrentPieceIndex, i];
        }

        
    }
    
    void SpawnVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            GameObject obj = Instantiate(cellPrefab, transform);
            obj.GetComponent<SpriteRenderer>().color = piceColor[currrentPieceIndex];
            cellObjects[i] = obj;
        }

        UpdateVisual();
    }

    void UpdateVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cellObjects[i].transform.position = new UnityEngine.Vector3(cells[i].x, cells[i].y, -0.1f);
        }
    }

    void Move(Vector2Int direction)
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cells[i] += direction;
        }

        UpdateVisual();
    }
}

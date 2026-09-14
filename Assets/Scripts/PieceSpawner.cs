using UnityEngine;
using System.Collections.Generic;

public class PieceSpawner : MonoBehaviour
{
    public static PieceSpawner Instance;
    private List<int> bag = new List<int>();

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public int GetNextPieceIndex()
    {
        EnsureBagCount(1);

        int index = bag[0];
        bag.RemoveAt(0);
        
        return index;
    }

    void RefillBag()
    {
        List<int> newBag = new List<int>();

        for(int i = 0; i < TetrominoData.Count; i++)
        {
            newBag.Add(i);
        }

        for(int i = 0; i < newBag.Count; i++)
        {
            int j = Random.Range(0, i + 1);
            (newBag[i], newBag[j]) = (newBag[j], newBag[i]);
        }

        bag.AddRange(newBag);
    }

    void EnsureBagCount(int minCount)
    {
        while(bag.Count < minCount)
        {
            RefillBag();
        }
    }

    public int PeekPieceIndex(int aheadIndex)
    {
        EnsureBagCount(aheadIndex + 1);

        return bag[aheadIndex];
    }
}

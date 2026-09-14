using UnityEngine;
using UnityEngine.Scripting;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("낙하 속도")]
    public float fallSpeed = 1.0f;
    public float softDropInterval = 0.05f;

    [Header("좌우 이동 속도")]
    public float DasDelay = 0.2f;
    public float ArrInterval = 0.05f;
    
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;   
        }

        Instance = this;
    }
}

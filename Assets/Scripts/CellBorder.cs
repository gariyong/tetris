using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CellBorder : MonoBehaviour
{
    void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = CellSpriteFactory.BorderOnlySprite;
        sr.color = Color.white;
    }
}

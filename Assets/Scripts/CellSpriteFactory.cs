using UnityEngine;

public static class CellSpriteFactory
{
    private static Sprite borderOnlySprite;

    public static Sprite BorderOnlySprite
    {
        get
        {
            if (borderOnlySprite == null)
            {
                borderOnlySprite = CreateBorderOnlySprite();
            }
            return borderOnlySprite;
        }
    }

    private static Sprite CreateBorderOnlySprite(int size = 64, int thickness = 2)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color transparent = new Color(0, 0, 0, 0);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool isBorder = x < thickness || x >= size - thickness ||
                                y < thickness || y >= size - thickness;

                texture.SetPixel(x, y, isBorder ? Color.white : transparent); // black -> white
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
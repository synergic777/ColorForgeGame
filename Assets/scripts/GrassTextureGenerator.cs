using UnityEngine;

public class GrassTextureGenerator : MonoBehaviour
{
    public int width = 20;
    public int height = 15;
    public Sprite tileA; // sprite trawy A
    public Sprite tileB; // sprite trawy B
    public float pixelsPerUnit = 100f;

    void Start()
{
    SpriteRenderer existingSR = GetComponent<SpriteRenderer>();
    if (existingSR != null && existingSR.sprite != null)
    {
        Debug.Log("Grass map already exists. Skipping generation.");
        return;
    }

    GenerateGrass();
}

    void GenerateGrass()
    {
        // Tworzymy teksturę o odpowiednich wymiarach
        Texture2D texture = new Texture2D(width * (int)tileA.rect.width, height * (int)tileA.rect.height);
        texture.filterMode = FilterMode.Point;

        // Generujemy mapę
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Sprite currentTile = ((x + y) % 2 == 0) ? tileA : tileB;
                CopySpriteToTexture(texture, currentTile, x, y);
            }
        }

        texture.Apply();

        // Tworzymy Sprite i dodajemy SpriteRenderer
        Sprite mapSprite = Sprite.Create(texture,
                                         new Rect(0, 0, texture.width, texture.height),
                                         new Vector2(0.5f, 0.5f),
                                         pixelsPerUnit);

        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = mapSprite;

        Debug.Log("Grass map generated.");

    }

    void CopySpriteToTexture(Texture2D targetTexture, Sprite sprite, int gridX, int gridY)
    {
        Texture2D spriteTex = sprite.texture;
        Rect rect = sprite.textureRect;
        Color[] pixels = spriteTex.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);

        int startX = gridX * (int)rect.width;
        int startY = gridY * (int)rect.height;

        targetTexture.SetPixels(startX, startY, (int)rect.width, (int)rect.height, pixels);
    }
}
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public GameObject grassPrefab; // prefab trawy
    public GameObject grassPrefab2;
    public int width = 20;         // szerokość w kratkach
    public int height = 15;        // wysokość w kratkach
    public float gridSize = 1f;    // wielkość kratki

    void Start()
    {
        GenerateGrass();
    }

    void GenerateGrass()
    {
        for(int x = -50; x < width; x++)
        {
            for(int y = -50; y < height; y++)
            {

                Vector2 pos = new Vector2(x * gridSize, y * gridSize);
                if((x+y)%2 == 0)
                Instantiate(grassPrefab, pos, Quaternion.identity, transform);
                else
                Instantiate(grassPrefab2, pos, Quaternion.identity, transform);
            }
        }
    }
}

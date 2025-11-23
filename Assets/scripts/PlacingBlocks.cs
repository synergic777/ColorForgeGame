using UnityEngine;

public class PlacingBlocks : MonoBehaviour
{
    public Transform placePoint;
    public Inventory inventory;  // nowa referencja do inventory
    public LayerMask blockMask;

    public float gridSize = 1f;

    void Update()
    {
        // Zmiana slotu przez cyfry 1-9
        for(int i=0; i<inventory.slots.Length; i++)
        {
            if(Input.GetKeyDown(KeyCode.Alpha1 + i))
                inventory.SelectSlot(i);
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            PlaceBlock();
        }
    }

    
    Vector2 SnapToGrid(Vector2 originalPosition)
    {
        float x = Mathf.Round(originalPosition.x / gridSize) * gridSize;
        float y = Mathf.Round(originalPosition.y / gridSize) * gridSize;
        return new Vector2(x, y);
    }
    void PlaceBlock()
    {
        Vector2 placePosition = SnapToGrid(placePoint.position); // <-- teraz pozycja jest w gridzie

        Collider2D hitCollider = Physics2D.OverlapCircle(placePosition, 0.1f, blockMask);

        if(hitCollider != null && hitCollider.CompareTag("Player"))
            hitCollider = null;

        if(hitCollider == null)
        {
            GameObject selectedBlock = inventory.GetSelectedBlock();
            if(selectedBlock != null)
                Instantiate(selectedBlock, placePosition, Quaternion.identity);
        }
        else
        {
            Debug.Log("Cannot place block here, space is occupied.");
        }
    }
}

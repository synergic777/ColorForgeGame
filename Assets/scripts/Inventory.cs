using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public string slotName;
    public GameObject blockPrefab;
}

public class Inventory : MonoBehaviour
{
    public InventorySlot[] slots;
    public int selectedIndex = 0;

    public GameObject GetSelectedBlock()
    {
        if(slots.Length == 0) return null;
        return slots[selectedIndex].blockPrefab;
    }

    public void SelectSlot(int index)
    {
        if(index >= 0 && index < slots.Length)
            selectedIndex = index;
    }
}

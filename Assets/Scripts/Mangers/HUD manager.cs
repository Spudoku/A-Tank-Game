
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class HUDmanager : MonoBehaviour
{
    [Header("Inventory HUD")]
    [SerializeField] GameObject InventoryHUD;
    [SerializeField] GameObject slotPrefab;
    [SerializeField] Inventory targetInventory; // the specific inventory to display;
    [SerializeField] private Color unselectedColor;
    [SerializeField] private Color selectedColor;

    [SerializeField] private List<GameObject> inventorySlots = new List<GameObject>();

    void Awake()
    {
        // Inventory Stuff
        InitInventory();
        targetInventory.hUDmanager = this;
        // add slots
        for (int i = 0; i < targetInventory.Size(); i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, InventoryHUD.transform);
            inventorySlots.Add(newSlot);
        }
    }

    #region Inventory
    private void InitInventory()
    {

    }

    public void UpdateHudAtIndex(int index, Item item, int count)
    {
        InventorySlot slot = GetSlotAtIndex(index);
        if (index < 0)
        {
            // clear item at that slot
            slot.ClearItem();
        }
        else
        {
            slot.SetItem(item, count);
        }
    }

    private InventorySlot GetSlotAtIndex(int index)
    {
        Debug.Log($"[hudManager.GetSlotAtIndex] trying to access slot at index {index}");
        return inventorySlots[index].GetComponent<InventorySlot>();
    }

    public void SelectItemAtIndex(int index)
    {
        foreach (GameObject slot in inventorySlots)
        {
            Image background = slot.GetComponent<Image>();
            background.color = unselectedColor;
        }
        Image selectedBackground = inventorySlots[index].GetComponent<Image>();
        selectedBackground.color = selectedColor;

    }

    #endregion

}

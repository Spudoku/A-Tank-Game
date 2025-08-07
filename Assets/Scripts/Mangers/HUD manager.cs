
using System.Collections.Generic;
using UnityEngine;

public class HUDmanager : MonoBehaviour
{
    [Header("Inventory HUD")]
    [SerializeField] GameObject InventoryHUD;
    [SerializeField] GameObject slotPrefab;
    [SerializeField] Inventory targetInventory; // the specific inventory to display;

    [SerializeField] private List<GameObject> inventorySlots = new List<GameObject>();

    void Awake()
    {
        // Inventory Stuff
        InitInventory();
        targetInventory.hUDmanager = this;
        // add slots
        for (int i = 0; i < targetInventory.inventorySize; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, InventoryHUD.transform);
            inventorySlots.Add(newSlot);
        }
    }

    #region Inventory
    private void InitInventory()
    {

    }

    private InventorySlot GetSlotAtIndex(int index)
    {
        return inventorySlots[index].GetComponent<InventorySlot>();
    }

    #endregion

}

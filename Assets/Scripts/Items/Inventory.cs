
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public bool isTarget = false;
    public static int inventorySize = 10;

    [SerializeField] private Dictionary<Item, int> inventory = new Dictionary<Item, int>();
    public List<Item> inventoryList = new List<Item>(inventorySize);

    [Header("Active Item")]
    [SerializeField] private Item activeItem = null;
    private int selectedIndex = 0;
    [SerializeField] private float cooldown;

    public bool initialized = false;

    [Header("Debug")]
    [SerializeField] string activeItemName;
    [SerializeField] int selectedIndexDebug;

    public HUDmanager hUDmanager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hUDmanager.SelectItemAtIndex(0);
        for (int i = 0; i < inventorySize; i++)
        {
            inventoryList.Add(null);
        }
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (isTarget)
        {
            ChangeSelectedIndex(InputManager.MouseScrollInput);
        }
        if (activeItem == null)
        {
            activeItemName = "NULL";
        }
        else
        {
            activeItemName = activeItem.name;
        }

        selectedIndexDebug = selectedIndex;
    }

    public void SwitchToItem(Item item)
    {
        if (!inventory.ContainsKey(item))
        {
            Debug.Log($"[Inventory.SwitchToItem] cannot switch to {item.itemName} because it is not in the inventory");
        }
        activeItem = item;

        cooldown = 0;
    }

    // activate the item's Action and remove one instance of the item
    public void UseActiveItem()
    {
        if (activeItem == null)
        {
            return;
        }
        activeItem.Use();
        cooldown = activeItem.useSpeed;
        RemoveItem(activeItem, 1);
    }

    public void AddItem(Item item, int count)
    {
        if (inventory.Count >= inventorySize)
        {
            Debug.Log($"[Inventory.AddItem] inventory is full!");
            return;
        }

        if (!inventory.ContainsKey(item))
        {
            if (inventoryList.Contains(null))
            {
                inventoryList[IndexOf(null)] = item;
            }
            else
            {
                inventoryList.Add(item);
            }

            inventory.Add(item, 0);
        }

        inventory[item] += count;
        Debug.Log($"[Inventory.AddItem] added item {item.itemName}x{count} to inventory");
        UpdateHudAtIndex(inventoryList.IndexOf(item));
    }

    public void RemoveItem(Item item, int count)
    {
        if (!inventory.ContainsKey(item))
        {
            Debug.Log($"[Inventory.AddItem] cannot remove {item.itemName}; none found in inventory");
        }

        if (count > inventory[item])
        {
            Debug.Log($"[Inventory.AddItem] cannot remove {count} of {item.itemName} from inventory!");
            return;
        }
        if (count == inventory[item])
        {
            inventoryList[IndexOf(item)] = null;
            // inventoryList.Remove(item);
            inventory.Remove(item);
        }



        inventory[item] -= count;
        Debug.Log($"[Inventory.AddItem] removed item {item.itemName}x{count} from inventory");
        UpdateHudAtIndex(inventoryList.IndexOf(item));
    }

    public int IndexOf(Item item)
    {
        return inventoryList.IndexOf(item);
    }

    public int Size()
    {
        return inventorySize;
    }

    public Dictionary<Item, int> GetInventory()
    {
        return inventory;
    }

    void UpdateHudAtIndex(int index)
    {
        hUDmanager.UpdateHudAtIndex(index, inventoryList[index], inventory[inventoryList[index]]);
    }

    private void ChangeSelectedIndex(float amount)
    {
        if (amount == 0)
        {
            return;
        }
        selectedIndex += (int)amount;
        if (selectedIndex >= inventoryList.Count)
        {
            selectedIndex = 0;
        }
        else if (selectedIndex < 0)
        {
            selectedIndex = inventoryList.Count - 1;
        }
        Debug.Log($"[Inventory.ChangeSelectedIndex] trying to access index {selectedIndex}");
        activeItem = inventoryList[selectedIndex];

        hUDmanager.SelectItemAtIndex(selectedIndex);
    }


}

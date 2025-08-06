using System;
using System.Collections.Generic;
using Mono.Cecil;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int inventorySize = 10;

    [SerializeField] private Dictionary<Item, int> inventory = new Dictionary<Item, int>();
    [SerializeField] private List<Item> test;

    [Header("Active Item")]
    [SerializeField] private Item activeItem = null;
    [SerializeField] private float cooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        cooldown -= Time.deltaTime;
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
            test.Add(item);
            inventory.Add(item, 0);
        }

        inventory[item] += count;
        Debug.Log($"[Inventory.AddItem] added item {item.itemName}x{count} to inventory");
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
            test.Remove(item);
            inventory.Remove(item);
        }



        inventory[item] += count;
        Debug.Log($"[Inventory.AddItem] removed item {item.itemName}x{count} from inventory");
    }


}

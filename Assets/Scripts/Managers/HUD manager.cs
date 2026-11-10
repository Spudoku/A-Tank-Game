
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

// this also doubles as an inventory manager
public class HUDmanager : MonoBehaviour
{
	[Header("Inventory HUD")]
	[SerializeField] GameObject InventoryHUD;
	[SerializeField] GameObject slotPrefab;
	[SerializeField] Inventory targetInventory; // the specific inventory to display;
	[SerializeField] private Color unselectedColor;
	[SerializeField] private Color selectedColor;

	[SerializeField] private List<GameObject> inventorySlots = new List<GameObject>();
	[SerializeField] private TMP_Text itemNameLabel;

	void Awake()
	{
		InitInventoryHUD(targetInventory);
	}

	void OnEnable()
	{

		Inventory.UpdateInventoryHUDAtIndex += UpdateInventoryHUDAtIndex;
		Inventory.InitInventoryHUD += InitInventoryHUD;
		Inventory.SelectHUDItemAtIndex += SelectHUDItemAtIndex;


	}

	void OnDisable()
	{
		Inventory.UpdateInventoryHUDAtIndex -= UpdateInventoryHUDAtIndex;
		Inventory.InitInventoryHUD -= InitInventoryHUD;
		Inventory.SelectHUDItemAtIndex -= SelectHUDItemAtIndex;
	}

	void Update()
	{



		if (targetInventory)
		{
			DisplayActiveItemName();
			targetInventory.UpdateInventory(InputManager.MouseScrollInput, InputManager.useWasPressed);
		}
	}

	#region Inventory


	public void InitInventoryHUD(Inventory inventory)
	{
		Debug.Log("[HUDManager.InitInventoryHUD]");
		if (inventory != targetInventory || targetInventory == null)
			return;

		targetInventory.InitInventory();


		Debug.Log($"[HUDManager.InitInventoryHUD] initializing {targetInventory.Size()} slots in total!");
		for (int i = 0; i < targetInventory.Size(); i++)
		{
			GameObject newSlot = Instantiate(slotPrefab, InventoryHUD.transform);
			inventorySlots.Add(newSlot);
		}
		UpdateInventoryHUD();

	}

	public void UpdateInventoryHUD()
	{
		for (int i = 0; i < targetInventory.Size(); i++)
		{
			UpdateInventoryHUDAtIndex(i);
		}

	}

	public void UpdateInventoryHUDAtIndex(int index)
	{
		// Debug.Log($"[UpdateInventoryHUDAtIndex] targetInventoryExists? {targetInventory != null}");
		// Debug.Log($"[UpdateInventoryHUDAtIndex] stack is supposed to be {targetInventory.ItemAtIndex(index).Item.itemName}");
		Debug.Log($"[HudManager.UpdateInventoryHUDAtIndex] index: {index}");
		ItemStack stack = targetInventory.ItemAtIndex(index);
		InventorySlot slot = inventorySlots[index].GetComponent<InventorySlot>();
		if (stack == null)
		{

			slot.ClearItem();
		}
		else
		{
			slot.SetItem(stack);
		}
	}

	private void DisplayActiveItemName()
	{
		if (itemNameLabel == null)
		{
			return;
		}
		Item item = targetInventory.GetActiveItem();
		if (item != null)
		{
			itemNameLabel.text = item.itemName;
		}
		else
		{
			itemNameLabel.text = "";
		}


	}


	public void SelectHUDItemAtIndex(int index)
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


using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

// this also doubles as an inventory manager
public class HUDmanager : MonoBehaviour
{

	public static HUDmanager Instance;
	[Header("Inventory HUD")]
	[SerializeField] GameObject InventoryHUD;
	[SerializeField] GameObject slotPrefab;
	[SerializeField] Inventory targetInventory; // the specific inventory to display;
	[SerializeField] private Color unselectedColor;
	[SerializeField] private Color selectedColor;

	[SerializeField] private List<GameObject> inventorySlots = new List<GameObject>();
	[SerializeField] private TMP_Text itemNameLabel;

	[SerializeField] private LevelFailUI levelFailUI;
	[SerializeField] private LevelWinUI levelWinUI;
	[SerializeField]
	private CampaignEndUI campaignEndUI;

	[Header("Timer")]
	[SerializeField] private LevelTimer levelTimer;

	void Awake()
	{
		if (Instance != null && Instance != this)
		{
			// Destroy the entire duplicate GameObject, not just the script component
			Destroy(gameObject);
			return;
		}

		// 2. Set this as the instance
		Instance = this;

		InitInventoryHUD(targetInventory);

		StartCoroutine(FindLevelUI());

		StartCoroutine(FindLevelTimer());
	}

	void OnEnable()
	{

		Inventory.UpdateInventoryHUDAtIndex += UpdateInventoryHUDAtIndex;
		Inventory.InitInventoryHUD += InitInventoryHUD;
		Inventory.SelectHUDItemAtIndex += SelectHUDItemAtIndex;

		SceneManager.sceneLoaded += FindLevelUI;
	}

	void OnDisable()
	{
		Inventory.UpdateInventoryHUDAtIndex -= UpdateInventoryHUDAtIndex;
		Inventory.InitInventoryHUD -= InitInventoryHUD;
		Inventory.SelectHUDItemAtIndex -= SelectHUDItemAtIndex;

		SceneManager.sceneLoaded -= FindLevelUI;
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
		// Debug.Log($"[HudManager.UpdateInventoryHUDAtIndex] index: {index}");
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

	public void GivePlayerItems(ItemStack[] items)
	{
		if (targetInventory)
		{
			Debug.Log("Giving players items...?");
			targetInventory.AddItems(items);
		}
	}

	#endregion

	#region Level End Event 

	private void FindLevelUI(Scene scene, LoadSceneMode mode)
	{

		StartCoroutine(FindLevelUI());
	}

	private IEnumerator FindLevelUI()
	{
		// wait two frames for things to finish loading
		yield return null;
		yield return null;

		levelFailUI = null;
		levelWinUI = null;
		campaignEndUI = null;

		LevelFailUI[] uis = FindObjectsByType<LevelFailUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);

		foreach (LevelFailUI ui in uis)
		{
			if ((ui.GetType() == typeof(LevelFailUI)) && levelFailUI == null)
			{
				levelFailUI = ui;
				levelFailUI.gameObject.SetActive(false);
			}
			if ((ui.GetType() == typeof(LevelWinUI)) && levelWinUI == null)
			{
				levelWinUI = (LevelWinUI)ui;
				levelWinUI.gameObject.SetActive(false);
			}
			if ((ui.GetType() == typeof(CampaignEndUI)) && campaignEndUI == null)
			{
				campaignEndUI = (CampaignEndUI)ui;
				campaignEndUI.gameObject.SetActive(false);
			}
		}


		if (!levelFailUI)
		{
			Debug.LogWarning("[HUDManager] warning: no FailUI found!");
			// yield return null;
		}
		if (!levelWinUI)
		{
			Debug.LogWarning("[HUDManager] warning: no levelWinUI found!");
			// yield return null;
		}

		// campaignEndUI = FindFirstObjectByType<CampaignEndUI>(FindObjectsInactive.Include);
		if (!campaignEndUI)
		{
			Debug.LogWarning("[HUDManager] warning: no campaignEndUI found!");
			// yield return null;
		}


	}
	public void ExecuteFailUI()
	{

		if (levelFailUI)
		{
			levelFailUI.ShowUI("bleh");
		}
	}

	public void ExecuteWinUI()
	{

		if (levelWinUI)
		{
			levelWinUI.ShowUI("bleh");
		}
	}

	public void ExecuteCampaignWinUI()
	{

		if (campaignEndUI)
		{
			campaignEndUI.ShowUI("bleh");
		}
	}

	public void HideAllFailUI()
	{
		if (campaignEndUI)
		{
			campaignEndUI.gameObject.SetActive(false);
		}
		if (levelWinUI)
		{
			levelWinUI.gameObject.SetActive(false);
		}
		if (levelFailUI)
		{
			levelFailUI.gameObject.SetActive(false);
		}
	}


	#endregion

	#region Level Timer
	private IEnumerator FindLevelTimer()
	{
		// wait 2 frames 
		yield return null;
		yield return null;

		levelTimer = FindFirstObjectByType<LevelTimer>();

		if (!levelTimer)
		{
			Debug.LogWarning("[HUDManager.FindLevelTimer] No level timer found!");
		}
	}

	public void SetLevelTimer(float value)
	{
		if (levelTimer)
		{
			levelTimer.SetTime(value);
		}
		else
		{
			Debug.LogWarning("[HUDManager.SetLevelTimer] No level timer assigned to HUDManager!");
		}
	}
	#endregion

}

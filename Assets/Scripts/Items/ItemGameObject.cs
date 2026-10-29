using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
// represents a gameObject that contains an Item;
public class ItemGameObject : MonoBehaviour
{
	public static event Action<GameObject> OnTrackGO;
	public static event Action<GameObject> OnUntrackGO;
	public Item Item;
	public int count;

	private ItemStack stack;

	private Rigidbody2D rb;

	bool isCollected = false;
	SpriteRenderer spriteRenderer;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Awake()
	{
		if (count <= 0)
		{
			count = 1;
		}

		stack = new ItemStack(Item, count);
		spriteRenderer = GetComponent<SpriteRenderer>();
		spriteRenderer.sprite = Item.sprite;
	}

	void OnTriggerEnter2D(Collider2D collision)
	{
		Inventory inventory = collision.gameObject.GetComponentInParent<Inventory>();


		if (!isCollected && inventory != null && inventory.HasCapacityForItem(Item))
		{
			isCollected = true;
			Pickup(inventory);
			StartCoroutine(DespawnSequence());
		}
	}

	void Pickup(Inventory inventory)
	{
		// detect an inventory and add <count> of this item to that number
		inventory.AddItem(stack);
	}

	private IEnumerator DespawnSequence()
	{
		yield return null;
		// NPCManager.Instance.UnTrackGameObject(gameObject);
		OnUntrackGO?.Invoke(gameObject);

		Destroy(gameObject);
	}
}

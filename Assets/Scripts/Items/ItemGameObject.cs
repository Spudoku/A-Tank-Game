using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
// represents a gameObject that contains an Item;
public class ItemGameObject : MonoBehaviour
{

    public Item Item;
    public int count;

    private Rigidbody2D rb;

    bool isCollected = false;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (count <= 0)
        {
            count = 1;
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = Item.sprite;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Inventory inventory = collision.gameObject.GetComponentInParent<Inventory>();
        if (inventory != null)
        {
            Debug.Log($"[ItemGameObject.OnTriggerEnter2D] inventory can hold this item? {inventory.HasCapacityForItem(Item)}");
        }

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
        inventory.AddItem(Item, count);
    }

    private IEnumerator DespawnSequence()
    {
        yield return null;
        Destroy(gameObject);
    }
}

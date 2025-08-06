using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
// represents a gameObject that contains an Item;
public class ItemGameObject : MonoBehaviour
{

    public Item Item;
    public int count;

    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (count <= 0)
        {
            count = 1;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // trigger pick up logic if applicable
    }

    void Pickup()
    {
        // detect an inventory and add <count> of this item to that number
    }
}

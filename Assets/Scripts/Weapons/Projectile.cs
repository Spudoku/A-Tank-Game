using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Weapon Statistics")]
    public float Damage;

    [Header("Cosmetics")]
    AudioClip hitSFX;
    public GameObject owner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (owner != null && collision.gameObject == owner)
        {
            return;
        }
        Destroy(gameObject);
    }
}

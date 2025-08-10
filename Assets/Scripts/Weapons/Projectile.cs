using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Weapon Statistics")]
    public float Damage;
    public bool heals = false;

    [SerializeField] protected float blastRadius = 0;


    [Header("Cosmetics")]


    [SerializeField] private ParticleSystem trail;
    [SerializeField] private ParticleSystem hitParticles;

    [Header("Sounds")]
    AudioClip hitSFX;

    [Header("Other")]

    public GameObject owner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hitParticles != null)
        {
            hitParticles.Play();
        }


        List<DamageableObject> targets = new List<DamageableObject>();
        // determine which objects should take damage
        if (blastRadius > 0)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, blastRadius);
            foreach (Collider2D collider in colliders)
            {
                if (owner != null && collider.gameObject != owner && collider.gameObject.TryGetComponent<DamageableObject>(out var damageableObject))
                {
                    targets.Add(damageableObject);
                }
            }
        }
        else
        {
            if (owner != null && collision.gameObject != owner && collision.gameObject.TryGetComponent<DamageableObject>(out var damageableObject))
            {
                targets.Add(damageableObject);
            }
        }

        // apply damage or healing to objects
        foreach (DamageableObject target in targets)
        {
            if (heals)
            {
                target.Heal(Damage);
            }
            else
            {
                target.Damage(Damage);
            }
        }


        Destroy(gameObject);
    }

}

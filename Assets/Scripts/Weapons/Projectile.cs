using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Weapon Statistics")]
    public float Damage;
    [SerializeField] float blastRadius;
    public bool heals = false;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionDamage = 0;


    [Header("Cosmetics")]



    [Header("Sounds")]
    AudioClip hitSFX;

    [Header("Other")]
    public WeaponInstruction[] onHitInstructions;
    public GameObject owner;


    bool hasHit = false;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (explosionPrefab != null && blastRadius <= 0f)
        {
            blastRadius = 0.25f;
        }

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 v = rb.linearVelocity;
        float angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Projectile>(out var proj))
        {
            return;
        }


        if (hasHit)
        {
            return;
        }
        hasHit = true;


        if (hitSFX != null)
        {
            AudioSource.PlayClipAtPoint(hitSFX, transform.position);
        }


        DamageableObject damageableObject = collision.GetComponentInParent<DamageableObject>();

        // determine which objects should take damage
        if (!(owner != null && collision.gameObject == owner) && damageableObject != null)
        {
            if (heals)
            {
                damageableObject.Heal(Damage);
            }
            else
            {
                damageableObject.Damage(Damage);
            }
        }

        if (explosionPrefab != null)
        {
            InitiateExplosion();
        }
        // execute any instructions
        foreach (WeaponInstruction instruction in onHitInstructions)
        {
            Debug.Log($"[Projectile.OnCollisionEnter2D] Attempting to execute instruction {instruction.GetInstructionType()}");
            instruction.SetOwner(owner);
            instruction.AssignPositionAndRotation(transform.position, transform.rotation);
            instruction.Execute();
        }

        Destroy(gameObject);
    }

    private void InitiateExplosion()
    {
        GameObject explosionGO = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Explosion explosion = explosionGO.GetComponent<Explosion>();
        if (explosion != null)
        {
            explosion.Initiate(owner, blastRadius, explosionDamage, heals);
        }
    }



}

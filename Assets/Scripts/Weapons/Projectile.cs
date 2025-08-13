using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Weapon Statistics")]
    public float Damage;
    [SerializeField] float blastRadius;
    public bool heals = false;


    [SerializeField] private GameObject explosionPrefab;


    [Header("Cosmetics")]
    [SerializeField] private static GameObject explosionParticlePlayer;

    [SerializeField] private ParticleSystem trail;



    [Header("Sounds")]
    AudioClip hitSFX;

    [Header("Other")]
    public WeaponInstruction[] onHitInstructions;
    public GameObject owner;


    bool hasHit = false;

    private Rigidbody2D rb;

    List<DamageableObject> targets = new List<DamageableObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();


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




        // determine which objects should take damage
        if (blastRadius > 0 && explosionPrefab != null)
        {
            InitiateExplosion();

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

    }



}

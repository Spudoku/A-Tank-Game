using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Weapon Statistics")]
    public float Damage;
    public float knockbackMultiplier = 1f;
    [SerializeField] float blastRadius;
    public bool heals = false;

    public bool canDamageOwner = false;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionDamage = 0;
    [SerializeField] private float explosionForce = 0;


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
        Rigidbody2D collisionRB = collision.gameObject.GetComponentInParent<Rigidbody2D>();
        // apply force
        if (collision.gameObject.TryGetComponent<Rigidbody2D>(out var colliderRB))
        {
            Debug.DrawLine(transform.position, (Vector2)transform.position + rb.mass * rb.linearVelocity, Color.blue, 5f);
            // colliderRB.AddForce((collision.transform.position - transform.position) * rb.mass * rb.linearVelocity, ForceMode2D.Impulse);
            colliderRB.AddForce(knockbackMultiplier * rb.mass * rb.linearVelocity.normalized, ForceMode2D.Impulse);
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
        if (explosionGO.TryGetComponent<Explosion>(out var explosion))
        {
            explosion.Initiate(owner, blastRadius, explosionForce, explosionDamage, heals, canDamageOwner);
        }
    }



}

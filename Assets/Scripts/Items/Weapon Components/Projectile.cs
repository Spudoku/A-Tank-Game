using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Projectile : MonoBehaviour
{
	public static LayerMask LOSColliderBubbles;
	public static float DEFAULT_LIFETIME = 10.5f;
	private WaitForSeconds default_timer = new WaitForSeconds(DEFAULT_LIFETIME);
	[Header("Weapon Statistics")]
	public float Damage;
	public float knockbackMultiplier = 1f;
	[SerializeField] float blastRadius;
	public bool heals = false;

	public bool canDamageOwner = false;
	public float selfDamageMult = 0f;
	[SerializeField] private GameObject explosionPrefab;
	[SerializeField] private float explosionDamage = 0;
	[SerializeField] private float explosionForce = 0;


	[Header("Cosmetics")]



	[Header("Sounds")]
	[SerializeField] AudioSource audioSource;
	[SerializeField] AudioClip hitSFX;
	[SerializeField] AudioClip explodeSFX;

	[Header("Other")]
	public WeaponInstruction[] onHitInstructions;
	public GameObject owner;


	bool hasHit = false;

	private Rigidbody2D rb;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Awake()
	{
		LOSColliderBubbles = LayerMask.GetMask("LineOfSightBubbles");
		rb = GetComponent<Rigidbody2D>();
		if (explosionPrefab != null && blastRadius <= 0f)
		{
			blastRadius = 0.25f;
		}
		audioSource = GetComponent<AudioSource>();
		StartCoroutine(LifetimeTimer());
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
		GameObject collisionGO = collision.gameObject;
		if (collisionGO.TryGetComponent<Projectile>(out var proj))
		{
			return;
		}

		if ((LOSColliderBubbles.value & (1 << collisionGO.layer)) != 0)
		{
			Debug.Log("[Projectile] hit something in the LOSColliderBubble layer");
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

		Detonate_Projectile(collision.gameObject);




	}

	private void Detonate_Projectile(GameObject target)
	{
		if (explodeSFX != null)
		{
			AudioSource.PlayClipAtPoint(explodeSFX, transform.position);
		}

		if (target)
		{
			Rigidbody2D collisionRB = target.GetComponentInParent<Rigidbody2D>();
			// apply force
			if (target.TryGetComponent<Rigidbody2D>(out var colliderRB))
			{
				Debug.DrawLine(transform.position, (Vector2)transform.position + rb.mass * rb.linearVelocity, Color.blue, 5f);
				// colliderRB.AddForce((collision.transform.position - transform.position) * rb.mass * rb.linearVelocity, ForceMode2D.Impulse);
				colliderRB.AddForce(knockbackMultiplier * rb.mass * rb.linearVelocity.normalized, ForceMode2D.Impulse);
			}


			DamageableObject damageableObject = target.GetComponentInParent<DamageableObject>();

			// determine which objects should take damage
			if (owner != null && damageableObject != null)
			{

				DamageableObject.DealConditionalDamage(owner, damageableObject.gameObject, damageableObject, Damage, canDamageOwner, selfDamageMult, heals);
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
			explosion.Initiate(owner, blastRadius, explosionForce, explosionDamage, heals, canDamageOwner, selfDamageMult);
		}
	}

	private IEnumerator LifetimeTimer()
	{
		yield return default_timer;
		if (!hasHit)
		{
			Detonate_Projectile(null);
		}
	}

	public void InitalizeSounds(AudioClip explodeClip, AudioClip hitClip)
	{
		this.explodeSFX = explodeClip;
		this.hitSFX = hitClip;
	}

	public void InitializeWeapon(float damage = 1, float knockbackMult = 1, float blastRadius = 0, bool heals = false, bool canDamageOwner = false, GameObject explosionPrefab = null, float explosionDamage = 0, float explosionForce = 0)
	{
		this.Damage = damage;
		this.knockbackMultiplier = knockbackMult;
		this.blastRadius = blastRadius;
		this.heals = heals;
		this.canDamageOwner = canDamageOwner;
		this.explosionPrefab = explosionPrefab;
		this.explosionDamage = explosionDamage;
		this.explosionForce = explosionForce;
	}

	public void InitializeFromWeapon(Weapon weapon, GameObject owner)
	{
		// statistics
		this.Damage = weapon.Damage;
		this.knockbackMultiplier = weapon.knockbackMultiplier;
		this.blastRadius = weapon.blastRadius;
		this.heals = weapon.heals;
		this.canDamageOwner = weapon.canDamageOwner;
		this.explosionPrefab = weapon.explosionPrefab;
		this.explosionDamage = weapon.explosionDamage;
		this.explosionForce = weapon.explosionForce;
		this.selfDamageMult = weapon.selfDamageMult;

		// sounds
		this.explodeSFX = weapon.explodeSFX;
		this.hitSFX = weapon.hitSFX;

		this.owner = owner;
	}

}

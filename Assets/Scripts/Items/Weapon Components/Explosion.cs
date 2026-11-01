using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{


	private GameObject owner;

	private readonly Team team;
	private float blastRadius;
	private float blastForce;
	private float damage;

	private bool heals;
	private bool canDamageOwner;
	public float selfDamageMult = 0f;

	private bool hasExploded = false;

	[SerializeField] private float upwardsModifer = 3f;
	[SerializeField] float lifeTime = 0.25f;

	[Header("'Poof' effect")]
	[SerializeField] Color startColor = Color.white;
	[SerializeField] Color endColor;
	private Material mat;

	[Header("Particles")]
	[SerializeField] private ParticleSystem particles;
	private static int particleDensity = 55;    // particles per unit squared



	public void Initiate(GameObject owner, float blastRadius, float blastForce, float damage, bool heals, bool canDamageOwner, float selfDamageMult)
	{
		this.owner = owner;
		this.blastRadius = blastRadius;
		this.blastForce = blastForce;
		this.damage = damage;
		this.heals = heals;
		this.canDamageOwner = canDamageOwner;
		this.selfDamageMult = selfDamageMult;

		if (hasExploded)
		{
			return;
		}
		hasExploded = true;

		mat = gameObject.GetComponent<Renderer>().material;



		HandleParticles();
		StartCoroutine(Explode());
	}

	private IEnumerator Explode()
	{



		// Start hit detection
		Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, blastRadius);

		HashSet<Rigidbody2D> usedRBs = new();
		HashSet<DamageableObject> usedDOs = new();

		foreach (Collider2D collider in colliders)
		{
			DamageableObject damageableObject = collider.GetComponentInParent<DamageableObject>();
			GameObject target = collider.gameObject;

			// determine which objects should take damage
			if (damageableObject != null && !usedDOs.Contains(damageableObject))
			{
				usedDOs.Add(damageableObject);

				DamageableObject.DealConditionalDamage(owner, damageableObject.gameObject, damageableObject, damage, canDamageOwner, selfDamageMult, heals);

			}

			Rigidbody2D collisionRB = collider.gameObject.GetComponentInParent<Rigidbody2D>();
			// apply force
			if (collisionRB != null && !usedRBs.Contains(collisionRB))
			{
				usedRBs.Add(collisionRB);
				AddExplosionForce(collisionRB, collider, blastForce, transform.position, blastRadius, upwardsModifer, ForceMode2D.Impulse);
			}



		}


		// end hit detection
		// Debug.Log($"[Explosion.Explode] waiting for particles to dissapate!");

		// poof effect
		transform.localScale = new Vector2(blastRadius, blastRadius) * 2f;               // this is because diameter of circle is 1, but radius is 1/2 diameter
		Color currentColor = startColor;
		for (float t = 0f; t < lifeTime; t += Time.deltaTime)
		{
			float normalizedTime = t / lifeTime;
			//right here, you can now use normalizedTime as the third parameter in any Lerp from start to end
			currentColor = Color.Lerp(currentColor, endColor, normalizedTime);
			mat.color = currentColor;
			yield return null;
		}




		// Debug.Log($"[Explosion.Explode] destroying explosion object!");
		Destroy(gameObject);
	}



	// code from:
	// https://stackoverflow.com/questions/34250868/unity-addexplosionforce-to-2d
	private static void AddExplosionForce(Rigidbody2D rigidBody, Collider2D collider, float explosionForce, Vector2 explosionPosition, float explosionRadius, float upwardsModifier = 0.0f, ForceMode2D mode = ForceMode2D.Force)
	{
		Vector2 explosionDir = collider.ClosestPoint(explosionPosition) - explosionPosition;
		float explosionDistance = explosionDir.magnitude;

		// normalize without computing magnitude again
		if (upwardsModifier == 0f)
		{
			explosionDir /= explosionDistance;
		}
		else
		{
			explosionDir.y += upwardsModifier;
			explosionDir.Normalize();
		}
		Debug.DrawLine(rigidBody.position, rigidBody.position + explosionDir, Color.red, 5f);
		float force = Mathf.Lerp(0, explosionForce, 1 - explosionDistance);
		// Debug.Log($"[Explosion.AddExplosionForce] adding explosion force of magnitude {force}  to {rigidBody.name} in direction {explosionDir} (explosionDir magnitude = {explosionDir.magnitude}); explosion distance: {explosionDistance}");
		rigidBody.AddForce(force * explosionDir, mode);
	}

	private void HandleParticles()
	{



		var particleShape = particles.shape;
		particleShape.radius = blastRadius;

		// calculate area
		float area = Mathf.PI * blastRadius * blastRadius;

		var main = particles.main;
		main.maxParticles = Mathf.RoundToInt(area * particleDensity);

		main.startLifetime = new ParticleSystem.MinMaxCurve(0, lifeTime);
		main.startSpeed = new ParticleSystem.MinMaxCurve(0, blastRadius / lifeTime);
		// main.maxParticles = 1;
		particles.Play();
	}
}

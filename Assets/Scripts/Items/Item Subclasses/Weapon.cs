using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
	[Header("Launch Statistics")]
	public GameObject projectile;
	public float mass = 1f;
	public int projectileCount = 1;
	[Tooltip("Velocity of launched projectile = defaultForce / mass")]
	public float defaultForce;
	public float angleVariance;


	public Transform launchPoint;
	public GameObject owner;

	[Header("Weapon Statistics")]
	[Tooltip("Damage dealt on direct hits")]
	public float Damage;
	[Tooltip("Force applied to hit objects is: mass of projectile * knockbackMultiplier * linearVelocity")]
	public float knockbackMultiplier = 1f;
	[Tooltip("Size of explosion in units")]
	public float blastRadius;

	public GameObject explosionPrefab;
	[Tooltip("")]
	public float explosionDamage = 0;
	[Tooltip("")]
	public float explosionForce = 0;
	[Tooltip("")]

	public bool heals = false;

	public bool canDamageOwner = false;
	public float selfDamageMult = 0.8f;     // how much of the damage to self can be

	[Header("Sounds")]
	public AudioClip launchSFX;
	public AudioClip hitSFX;
	public AudioClip explodeSFX;

	public override void Use(GameObject user)
	{
		Use(user, 1.0f);

	}

	public void Use(GameObject user, float forceMult)
	{
		if (projectile.TryGetComponent<Projectile>(out var proj))
		{
			proj.owner = owner;
		}
		if (launchPoint != null)
		{
			Launch(user, launchPoint.position, launchPoint.rotation, forceMult);
		}
		else
		{
			Debug.Log($"[Weapon.Use] no launchPoint found.");
			Launch(user, new(), Quaternion.identity, forceMult);
		}
	}

	public override void Use(GameObject user, Vector2 location, Quaternion rotation)
	{
		if (projectile.TryGetComponent<Projectile>(out var proj))
		{
			proj.owner = owner;
		}


		Launch(user, location, rotation, 1.0f);
		// Debug.Log($"[{itemName}] performed the action!");
	}


	protected virtual void Launch(GameObject owner, Vector2 location, Quaternion rotation, float forceMult)
	{


		int launchCount = Math.Max(1, projectileCount);
		if (launchSFX != null)
		{
			AudioSource.PlayClipAtPoint(launchSFX, location);

		}
		for (int i = 0; i < launchCount; i++)
		{
			Quaternion variedRotation = rotation * Quaternion.AngleAxis(UnityEngine.Random.Range(-angleVariance, angleVariance), Vector3.forward);
			GameObject proj = Instantiate(projectile, location, variedRotation);
			Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();

			projRB.mass = mass;

			projRB.linearVelocity = (proj.transform.right.normalized * defaultForce * forceMult) / projRB.mass;
			if (proj.TryGetComponent<Projectile>(out var newProjComponent))
			{
				// newProjComponent.InitalizeSounds(explodeSFX, hitSFX);
				newProjComponent.InitializeFromWeapon(this, owner);
			}



		}

	}


}

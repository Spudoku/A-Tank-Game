using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
	public GameObject projectile;
	public float mass;
	public int projectileCount = 1;

	public float defaultForce;
	public float angleVariance;
	public Transform launchPoint;
	public GameObject owner;



	public override void Use()
	{
		Use(1.0f);

	}

	public void Use(float forceMult)
	{
		if (projectile.TryGetComponent<Projectile>(out var proj))
		{
			proj.owner = owner;
		}
		if (launchPoint != null)
		{
			Launch(launchPoint.position, launchPoint.rotation, forceMult);
		}
		else
		{
			Debug.Log($"[Weapon.Use] no launchPoint found.");
			Launch(new(), Quaternion.identity, forceMult);
		}
	}

	public override void Use(Vector2 location, Quaternion rotation)
	{
		if (projectile.TryGetComponent<Projectile>(out var proj))
		{
			proj.owner = owner;
		}


		Launch(location, rotation, 1.0f);
		// Debug.Log($"[{itemName}] performed the action!");
	}


	protected virtual void Launch(Vector2 location, Quaternion rotation, float forceMult)
	{


		int launchCount = Math.Max(1, projectileCount);
		for (int i = 0; i < launchCount; i++)
		{
			Quaternion variedRotation = rotation * Quaternion.AngleAxis(UnityEngine.Random.Range(-angleVariance, angleVariance), Vector3.forward);
			GameObject proj = Instantiate(projectile, location, variedRotation);
			Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
			projRB.linearVelocity = (proj.transform.right.normalized * defaultForce * forceMult) / projRB.mass;

		}

	}


}

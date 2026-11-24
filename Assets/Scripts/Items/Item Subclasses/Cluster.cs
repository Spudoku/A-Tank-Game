using UnityEngine;

[CreateAssetMenu(fileName = "Cluster", menuName = "Scriptable Objects/Cluster")]
public class Cluster : Weapon
{
	[Header("Cluster Stats")]
	[SerializeField] protected int projCount;


	public override void Use()
	{
		base.Use();

	}
	protected override void Launch(GameObject user, Vector2 location, Quaternion rotation, float forceMult)
	{
		if (projCount < 1)
		{
			projCount = 1;
		}
		for (int i = 0; i < projCount; i++)
		{
			Quaternion variedRotation = rotation * Quaternion.AngleAxis(Random.Range(-angleVariance, angleVariance), Vector3.forward);
			GameObject proj = Instantiate(projectile, location, variedRotation);
			Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
			projRB.linearVelocity = (proj.transform.right.normalized * defaultForce * forceMult) / projRB.mass;
			if (proj.TryGetComponent<Projectile>(out var newProjComponent))
			{
				// newProjComponent.InitalizeSounds(explodeSFX, hitSFX);
				newProjComponent.InitializeFromWeapon(this, user);
			}
		}

		// projRB.AddForce(launchPoint.transform.right.normalized * defaultForce, ForceMode2D.Impulse);
	}
}

using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Animations;

// Sentries are defined as stationary turrets that fire at the nearest target.
public class Sentry : EnemyAI
{

	[Header("Turret")]
	[SerializeField] private TurretGeneric turret;
	[SerializeField] RelativeTo rotateRelative;

	[Header("States")]
	[SerializeField] public SentryPatrolState patrolState;
	[SerializeField] public SentryAttackState attackState;

	[Header("Debug")]

	[SerializeField] Vector3 relative;



	[SerializeField] float maxRelativeRotation = 90f;


	[SerializeField] float targetAngle;
	[SerializeField] float actualAngle;

	[SerializeField] bool aimHigh = true;


	private enum RelativeTo
	{
		parentTransformUP,
		parentTransformRight,
		Vector2UP,
	}

	Vector2 trajectory;

	protected override void Awake()
	{
		base.Awake();

		stateMachine = new();

		patrolState = new(this);

	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created


	// Update is called once per frame
	protected override void Update()
	{
		base.Update();

		if (target != null)
		{
			ControlTurret();
		}


	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	#region state methods 
	public bool HasTarget()
	{
		return false;
	}

	public void TryToAttackTarget()
	{
		// rotate towards target

		// fire weapon
	}
	#endregion

	#region Turret



	private void ControlTurret()
	{
		// Control Turret
		if (turret != null)
		{
			Vector2? vector = WeaponAimer.GetTrajectory(launchPoint.position, target.transform.position, stats.primaryWeapon, aimHigh);
			if (vector.HasValue)
			{
				trajectory = vector.Value;
				// turret.LookAtPoint((Vector3)trajectory + turret.transform.position);



				turret.LookAtPoint(trajectory + (Vector2)transform.position);

				if (primaryUseTimer < 0)
				{
					// Debug.Log($"[Sentry.ControlTurret] attacking target at location {target.transform.position}; target name: {target.gameObject.name}");
					Attack();
				}


			}
			else
			{
				trajectory = Vector2.zero;
			}





		}
	}

	public void LookAtPoint(Vector2 point)
	{
		Debug.DrawLine(transform.position, point, Color.blue, 2f);
		Vector2 target = (point - (Vector2)transform.position).normalized;
		float targetAngle = Vector2.SignedAngle(relative, target);

		Quaternion rotation = Quaternion.Euler(0, 0, targetAngle);
		transform.right = rotation * relative;



	}
	#endregion
}

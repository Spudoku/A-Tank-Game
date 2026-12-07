using NUnit.Framework.Constraints;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.Animations;

// Sentries are defined as stationary turrets that fire at the nearest target.
public class Sentry : EnemyAI
{

	[Header("Turret")]
	[SerializeField] private TurretGeneric turret;


	[Header("States")]
	[SerializeField] public SentryPatrolState patrolState;
	[SerializeField] public SentryAttackState attackState;

	[Header("Debug")]

	[SerializeField] Vector3 relative;



	[SerializeField] float maxRelativeRotation = 90f;


	[SerializeField] float targetAngle;
	[SerializeField] float actualAngle;

	[SerializeField] bool aimHigh = true;

	[SerializeField] float aimTolerance = SentryStats.DEFAULT_AIM_TOLERANCE;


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
		attackState = new(this);

		// default starting state
		stateMachine.Initialize(patrolState);

		if (stats is SentryStats sentryStats)
		{

			turret.InitializeStats(sentryStats.maxRelativeRotation, sentryStats.rotationSpeed, sentryStats.rotateRelative);
			aimTolerance = sentryStats.aimTolerance;
		}
		else
		{
			turret.InitializeStats(SentryStats.DEFAULT_MAX_RELATIVE_ROTATION, SentryStats.DEFAULT_ROTATION_SPEED, SentryStats.DEFAULT_ROTATION_STYLE);

		}
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created


	// Update is called once per frame
	protected override void Update()
	{
		base.Update();

		if (target != null)
		{
			// ControlTurret();
		}


	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	#region state methods 
	public bool HasTarget()
	{
		return target != null;
	}

	public void TryToAttackTarget()
	{
		// rotate towards target

		// fire weapon

	}
	#endregion

	#region Turret
	public void EngageCurrentTarget()
	{
		// rotate turret so that it can attack
		if (turret)
		{
			Vector2? targetVector = WeaponAimer.GetTrajectory(launchPoint.position, target.transform.position, stats.primaryWeapon, aimHigh);
			if (targetVector.HasValue)
			{
				trajectory = targetVector.Value;
				float deltaRotation = turret.RotateTowardsDir(trajectory.normalized);               // difference between required angle and current
				if (deltaRotation < aimTolerance)
				{
					if (primaryUseTimer < 0)
					{
						// Debug.Log($"[Sentry.ControlTurret] attacking target at location {target.transform.position}; target name: {target.gameObject.name}");
						Attack();
					}
				}
			}

		}


	}





	public void IdleRotation()
	{

	}
	#endregion
}

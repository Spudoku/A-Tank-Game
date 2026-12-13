using UnityEngine;

[RequireComponent(typeof(DamageableObject))]
// [RequireComponent(typeof(TargetFinder))]
// [RequireComponent(typeof(LineOfSight))]
public class EnemyAI : MonoBehaviour
{
	[Header("Basics")]
	[SerializeField] protected EnemyStats stats;

	[SerializeField] protected LineOfSight los;
	[SerializeField] protected TargetFinder targetFinder;
	[SerializeField] protected DamageableObject damageableObject;

	[SerializeField] protected Transform launchPoint;

	[Header("Current state")]
	[SerializeField] protected GameObject target;

	[SerializeField] protected int currentPrimaryAmmo;
	[SerializeField] protected float primaryUseTimer;

	public StateMachine stateMachine;

	[Header("Physics")]
	// [SerializeField] protected Collider2D footColl;     // probably can remove and only include for mobile enemies such as tanks
	protected Rigidbody2D rb;
	[SerializeField] protected Vector2 moveVel;

	[SerializeField] protected bool isGrounded;

	[Header("Debug Tools")]
	public string currentState;
	[SerializeField] protected TrajectoryAimer trajectoryAimer;
	[SerializeField] protected float rectifyTimer;


	[SerializeField] protected Vector2 velocity;
	[SerializeField] protected float rotationVelocity;
	[SerializeField] protected float speed;

	[SerializeField] protected Vector2 targetVelocity;
	[SerializeField] protected float targetSpeed;


	[SerializeField] protected Vector2 forward;
	[SerializeField] protected float forwardMag;




	// Start is called once before the first execution of Update after the MonoBehaviour is created
	protected virtual void Awake()
	{
		damageableObject = GetComponent<DamageableObject>();
		rb = GetComponent<Rigidbody2D>();
		// damageableObject.MaxHealth = stats.maxHP;
		// damageableObject.CurHealth = stats.startingHP;
		// damageableObject.team = stats.team;

		// los = GetComponent<LineOfSight>();
		// targetFinder = GetComponent<TargetFinder>();
		if (targetFinder != null)
		{
			targetFinder.Initialize(los, stats.sightRange, stats.requireLOS, stats.team, stats.targetTeams);
		}


		currentPrimaryAmmo = stats.primaryAmmo;
		if (stats.infintePrimaryAmmo)
		{
			currentPrimaryAmmo = 2147483646;
		}

		damageableObject.InitBaseStats(stats);

	}

	// Update is called once per frame
	protected virtual void Update()
	{
		if (targetFinder != null)
		{
			target = targetFinder.target;
		}

		primaryUseTimer -= Time.deltaTime;
		rectifyTimer -= Time.deltaTime;

		stateMachine?.Update();

		currentState = stateMachine?.CurrentState?.GetType().Name;
	}

	protected virtual void FixedUpdate()
	{
		Weapon primaryWeapon = stats.primaryWeapon;

		if (trajectoryAimer)
		{
			// Debug.Log("[Enemy.Attack] attacking! using calc trajectory");
			float force = primaryWeapon.defaultForce;
			float mass = primaryWeapon.projectile.GetComponent<Rigidbody2D>().mass;
			Vector2 dir = launchPoint.right;
			trajectoryAimer.CalcTrajectory(launchPoint.position, mass, force, dir);
		}

		// Currently just debug info
		velocity = rb.linearVelocity;
		speed = velocity.magnitude;
		forward = transform.right;
		forwardMag = forward.magnitude;
		rotationVelocity = rb.angularVelocity;


		stateMachine?.FixedUpdate();
	}

	protected virtual void Move()
	{

	}

	protected virtual void Attack()
	{
		if (primaryUseTimer < 0 && stats.primaryWeapon != null && currentPrimaryAmmo > 0)
		{
			if (launchPoint == null)
			{
				Debug.LogError("[Enemy.Attack] Error: no launch point set to this enemy!");
				return;
			}
			primaryUseTimer = stats.primaryWeapon.useSpeed;
			if (!stats.infintePrimaryAmmo)
			{
				currentPrimaryAmmo--;
			}



			Weapon primaryWeapon = stats.primaryWeapon;

			primaryWeapon.Use(gameObject, launchPoint.position, launchPoint.rotation);
		}
	}


	public Transform GetTargetLocation()
	{
		if (!target)
		{
			return null;
		}

		return target.transform;
	}


	// protected virtual void CheckIfGrounded()
	// {
	// 	isGrounded = footColl.IsTouchingLayers(stats.GroundLayer);
	// }
}

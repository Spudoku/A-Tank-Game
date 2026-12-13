using System.Collections;

using UnityEngine;
[RequireComponent(typeof(DamageableObject))]

[RequireComponent(typeof(TrajectoryAimer))]
[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
	[SerializeField] private PlayerStats stats;

	[SerializeField] private Collider2D tracksColl;

	[SerializeField] private DamageableObject damageableObject;

	[SerializeField] private Rigidbody2D rb;
	private Vector2 moveVel;

	[SerializeField] private bool isGrounded;

	[Header("Inventory")]
	[SerializeField] private Inventory inventory;

	[Header("Turret")]
	[SerializeField] private TurretGeneric turret;
	[SerializeField] private TrajectoryAimer trajectoryAimer;

	[Header("")]
	[SerializeField] private WeaponAimIndicator weaponAimIndicator;

	[Header("Debug Tools")]

	[SerializeField] private float rectifyTimer;


	[SerializeField] Vector2 velocity;
	[SerializeField] float rotationVelocity;
	[SerializeField] float speed;

	[SerializeField] Vector2 targetVelocity;
	[SerializeField] float targetSpeed;


	[SerializeField] Vector2 forward;
	[SerializeField] float forwardMag;



	private RaycastHit2D groundHit;

	private bool inputEnabled = true;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		rb.gravityScale = stats.gravityScale;
		inventory = GetComponent<Inventory>();
		trajectoryAimer = GetComponent<TrajectoryAimer>();

		damageableObject = GetComponent<DamageableObject>();

		damageableObject.InitBaseStats(stats);
	}

	void Update()
	{
		ControlTurret();


		rectifyTimer -= Time.deltaTime;
		// Debug input
		// TODO: replace debug input

		if (inputEnabled)
		{
			if (Input.GetKeyDown(KeyCode.Space) && rectifyTimer < 0)
			{
				StartCoroutine(Rectify());
			}

			if (InputManager.useWasPressed || InputManager.useWasHeld)
			{
				inventory.UseActiveItem();
			}
		}


		UpdateWeaponAimer();
	}

	// Update is called once per frame
	void FixedUpdate()
	{
		IsGrounded();
		if (rectifyTimer < stats.rectifyCooldown)
		{
			// Debug.Log($"[PlayerController.FixedUpdate] transform.right: {transform.right}");
			if (isGrounded)
			{
				Move(stats.groundAcceleration, stats.groundDeceleration, InputManager.Movement);
			}
			else
			{

				Move(stats.airAcceleration, stats.airDeceleration, InputManager.Movement);

				AirRotation(InputManager.Movement.x, stats.airRotationAcceleration, stats.airRotationDamp);
			}
		}
		velocity = rb.linearVelocity;
		speed = velocity.magnitude;
		forward = transform.right;
		forwardMag = forward.magnitude;
		rotationVelocity = rb.angularVelocity;


	}

	#region Movement
	private void Move(float acceleration, float deceleration, Vector2 moveInput)
	{
		Vector2 slopeDirection = Vector2.Perpendicular(-transform.up).normalized;

		// Debug.Log($"[PlayerController.Move] slopeDirection: {slopeDirection}");
		if (moveInput != Vector2.zero)
		{
			// Debug.Log(groundHit.collider.gameObject);

			// Debug.DrawLine(transform.position, (Vector2)transform.position + slopeDirection, Color.red, 200f);


			float targetXVel = moveInput.x * stats.maxSpeed;
			Vector2 targetSlopeVelocity = slopeDirection * targetXVel;


			moveVel = Vector2.Lerp(moveVel, targetSlopeVelocity, acceleration * Time.fixedDeltaTime);
			// rb.linearVelocity = new Vector2(moveVel.x, moveVel.y);
			rb.linearVelocity = new(moveVel.x, rb.linearVelocity.y);
			targetVelocity = targetSlopeVelocity;
			targetSpeed = targetVelocity.magnitude;
		}
		else
		{

			moveVel = Vector2.Lerp(moveVel, Vector2.zero, deceleration * Time.fixedDeltaTime);
			rb.linearVelocity = new Vector2(moveVel.x, rb.linearVelocity.y);
		}

	}


	private void AirRotation(float direction, float rotationSpeed, float rotationDamp)
	{
		// TODO: fix air rotation by applying angular velocity
		if (direction == 0f)
		{
			rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0f, rotationDamp * Time.fixedDeltaTime * Mathf.Deg2Rad);
		}
		else
		{
			rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, -Mathf.Sign(direction) * stats.maxAirRotation, rotationSpeed * Time.fixedDeltaTime * Mathf.Deg2Rad);
		}

	}

	private void IsGrounded()
	{
		isGrounded = tracksColl.IsTouchingLayers(stats.GroundLayer);
	}

	public IEnumerator Rectify()
	{
		rb.linearVelocity = new();
		rb.angularVelocity = new();

		rectifyTimer = stats.rectifyCooldown + stats.rectifyTime;
		float elapsedTime = 0f;

		Quaternion startRotation = transform.rotation;
		Quaternion targetRotation = Quaternion.identity;
		Vector2 startPos = transform.position;
		Vector2 endPos = new(transform.position.x, transform.position.y + 0.5f);

		while (elapsedTime < stats.rectifyTime)
		{
			transform.SetPositionAndRotation(Vector2.Lerp(startPos, endPos, elapsedTime / stats.rectifyTime), Quaternion.Lerp(startRotation, targetRotation, elapsedTime / stats.rectifyTime));
			rb.linearVelocity = new();
			elapsedTime += Time.deltaTime;
			yield return null;
		}


	}

	#endregion

	#region Inventory

	#endregion

	#region Turret
	private void ControlTurret()
	{
		// Control Turret
		if (turret != null)
		{
			Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);


			Vector3 localMousePos = transform.InverseTransformPoint(mousePos);
			turret.LookAtPoint(mousePos);
		}
	}
	#endregion

	#region WeaponIndicator
	private void UpdateWeaponAimer()
	{

		Item current = inventory.GetActiveItem();

		if (current is Weapon weapon)
		{
			float powerMult = inventory.CalcForceMult();

			if (weaponAimIndicator)
			{
				weaponAimIndicator.gameObject.SetActive(true);

				weaponAimIndicator.CalcLen(powerMult);
				weaponAimIndicator.CalcHeight(weapon.angleVariance);
			}


			if (trajectoryAimer)
			{
				trajectoryAimer.isVisible = true;
				// Debug.Log("[Enemy.Attack] attacking! using calc trajectory");
				Transform launchPoint = inventory.launchPoint;
				float force = weapon.defaultForce * powerMult;
				float mass = weapon.projectile.GetComponent<Rigidbody2D>().mass;
				Vector2 dir = inventory.launchPoint.right;
				trajectoryAimer.CalcTrajectory(launchPoint.position, mass, force, dir);
			}
		}
		else
		{
			if (weaponAimIndicator)
			{
				weaponAimIndicator.gameObject.SetActive(false);
			}
			if (trajectoryAimer)
			{
				trajectoryAimer.isVisible = false;

			}
		}


	}
	#endregion

	public void SetInputEnabled(bool value)
	{
		inputEnabled = value;
	}
}
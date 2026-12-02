using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DemoDroneAI : EnemyAI
{
	private static readonly int HasTargetHash = Animator.StringToHash("HasTarget");
	[Header("States")]
	public DemoDronePatrolState patrolState;
	public DemoDroneAttackState attackState;

	[SerializeField] Animator animator;

	private DemoDroneStats demoDroneStats;

	private Vector2 groundDetectOffset;

	[Header("Drone-specific movement info")]
	[SerializeField] private bool isMovingHoriz = false;
	[SerializeField] private bool isMovingVert = false;

	protected override void Awake()
	{
		base.Awake();

		stateMachine = new();

		patrolState = new(this);
		attackState = new(this);

		stateMachine.Initialize(patrolState);

		if (stats is DemoDroneStats myDemoDroneStats)
		{
			demoDroneStats = myDemoDroneStats;
		}

		Collider2D collider = GetComponent<Collider2D>();
		Debug.Log($"[DemoDroneAI.Awake] bounds: {collider.bounds}");
		groundDetectOffset.y = (collider.bounds.min.y / 2f) + 0.1f;
		Debug.Log($"[DemoDroneAI.Awake] groundDetectOffset: {groundDetectOffset}");
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void FixedUpdate()
	{

		base.FixedUpdate();

		rb.AddForce(moveVel, ForceMode2D.Force);



		Vector2 newVel = rb.linearVelocity;


		float dampingFactor = stats.airDeceleration * Time.deltaTime;
		// decelerate

		if (!isMovingHoriz)
		{
			moveVel.x = Mathf.Lerp(moveVel.x, 0, dampingFactor);
			newVel.x = Mathf.Lerp(newVel.x, 0, dampingFactor);
		}

		if (!isMovingVert)
		{
			moveVel.y = Mathf.Lerp(moveVel.y, 0, dampingFactor);
			newVel.y = Mathf.Lerp(newVel.y, 0, dampingFactor);
		}
		rb.linearVelocity = Vector2.ClampMagnitude(newVel, stats.maxSpeed);
	}


	// get height off the ground
	public float GetDroneHeight()
	{

		RaycastHit2D hit = Physics2D.Raycast((Vector2)transform.position - groundDetectOffset, -transform.up, DemoDroneStats.GROUND_DETECT_RAY_LEN, demoDroneStats.airborneDetectionLayers);
		Debug.DrawRay((Vector2)transform.position - groundDetectOffset, -transform.up * DemoDroneStats.GROUND_DETECT_RAY_LEN, Color.red, 5f);
		if (hit)
		{

			return Vector2.Distance(hit.point, transform.position);
		}
		else
		{
			return DemoDroneStats.GROUND_DETECT_RAY_LEN;
		}


	}

	public bool HasTarget()
	{
		bool hasTarget = target != null;
		animator.SetBool(HasTargetHash, hasTarget);
		return hasTarget;

	}

	public void MaintainHeight()
	{
		float curHeight = GetDroneHeight();
		Debug.Log($"[DemoDroneAI.MaintainHeight] curHeight: {curHeight}");

		if (curHeight < demoDroneStats.targetFloatHeight)
		{
			// move upd
			isMovingVert = true;
			moveVel.y = Mathf.Lerp(moveVel.y, stats.maxSpeed, stats.airAcceleration * Time.deltaTime);
		}
		else if (Mathf.Approximately(curHeight, DemoDroneStats.GROUND_DETECT_RAY_LEN))
		{
			// move down?
			moveVel.y = Mathf.Lerp(moveVel.y, -stats.maxSpeed, (stats.airAcceleration + Physics2D.gravity.y) * Time.deltaTime);
			isMovingVert = true;
		}
		else
		{
			// stop moving vertically
			isMovingVert = false;
		}
	}

	public void MoveTowardsPoint(Vector2 point)
	{

		Vector2 dir = point - (Vector2)transform.position;
		float xDist = Mathf.Abs(dir.x);
		float dirSign = Mathf.Sign(dir.x);



		if (xDist > 1f)
		{
			isMovingHoriz = true;
			moveVel.x = Mathf.Lerp(moveVel.x, stats.maxSpeed * dirSign, stats.airAcceleration * Time.deltaTime);
		}
		else
		{
			isMovingHoriz = false;
		}
		Debug.Log($"[DemoDroneAI.MoveTowardsPoint] dir: {dir}, xDist: {xDist}; dirSign: {dirSign}");
	}

	public void StopMovingHoriz()
	{
		isMovingHoriz = false;
	}


}

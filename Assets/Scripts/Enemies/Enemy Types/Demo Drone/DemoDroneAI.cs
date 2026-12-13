using UnityEngine;
using UnityEngine.UIElements.Experimental;

[RequireComponent(typeof(Collider2D))]
public class DemoDroneAI : EnemyAI
{
	private const float STOP_TOLERANCE = 0.1f;
	private static readonly int HasTargetHash = Animator.StringToHash("HasTarget");
	[Header("States")]
	public DemoDronePatrolState patrolState;
	public DemoDroneAttackState attackState;

	[SerializeField] Animator animator;

	public DemoDroneStats demoDroneStats;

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


		float dampingFactor = stats.airDeceleration * Time.fixedDeltaTime;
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

	// code revised by AI 
	public void MaintainHeight()
	{
		float curHeight = GetDroneHeight();
		float vy = rb.linearVelocityY;

		// Debug.Log($"[DemoDroneAI.MaintainHeight] curHeight: {curHeight}");


		float targetHeight = demoDroneStats.targetFloatHeight;

		// predict where the drone would end if it stopped accelerating
		float stopDistance = vy / stats.airDeceleration;
		float predictedHeight = curHeight + stopDistance;
		float difference = predictedHeight - targetHeight;          // difference in predicted height and target

		if (Mathf.Abs(difference) <= STOP_TOLERANCE)
		{
			// cut off movement
			isMovingVert = false;
			moveVel.y = 0f;
		}
		else
		{
			isMovingVert = true;
			// go in the desired direction
			float desiredVy = predictedHeight < targetHeight ? stats.maxSpeed : -stats.maxSpeed;
			// lerp moveVel.y in desired direction
			moveVel.y = Mathf.Lerp(moveVel.y, desiredVy, stats.airAcceleration * Time.fixedDeltaTime);
		}


	}

	// currently redundant to pass a height value, no?
	public void MoveTowardsPoint(Vector2 point)
	{
		float curX = transform.position.x;
		float targetX = point.x;
		float vx = rb.linearVelocityX;
		float stopDistance = vx / stats.airDeceleration;
		float predictedX = curX + stopDistance;
		float difference = Mathf.Abs(predictedX - targetX);          // difference in predicted height and target

		if (difference <= STOP_TOLERANCE)
		{
			isMovingHoriz = false;
			moveVel.x = 0;
		}
		else
		{
			isMovingHoriz = true;
			float desiredVX = predictedX < targetX ? stats.maxSpeed : -stats.maxSpeed;
			moveVel.x = Mathf.Lerp(moveVel.x, desiredVX, stats.airAcceleration * Time.fixedDeltaTime);
		}

		// Vector2 dir = point - (Vector2)transform.position;
		// float xDist = Mathf.Abs(dir.x);
		// float dirSign = Mathf.Sign(dir.x);



		// if (xDist > 1f)
		// {
		// 	isMovingHoriz = true;
		// 	moveVel.x = Mathf.Lerp(moveVel.x, stats.maxSpeed * dirSign, stats.airAcceleration * Time.fixedDeltaTime);
		// }
		// else
		// {
		// 	isMovingHoriz = false;
		// }
		// Debug.Log($"[DemoDroneAI.MoveTowardsPoint] dir: {dir}, xDist: {xDist}; dirSign: {dirSign}");
	}

	public void StopMovingHoriz()
	{
		isMovingHoriz = false;
	}

	public float GetPatrolRadius()
	{
		if (demoDroneStats)
		{
			return demoDroneStats.patrolRadius;
		}

		return DemoDroneStats.DEFAULT_PATROL_RADIUS;
	}

}

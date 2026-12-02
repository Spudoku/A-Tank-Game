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
			// move up
		}
		else if (Mathf.Approximately(curHeight, DemoDroneStats.GROUND_DETECT_RAY_LEN))
		{

		}
		else
		{
			// stop moving vertically
		}
	}

	public void MoveTowardsPoint(Vector2 point)
	{

	}
}

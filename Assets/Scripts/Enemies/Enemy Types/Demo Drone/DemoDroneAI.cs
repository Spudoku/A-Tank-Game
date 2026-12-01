using UnityEngine;

public class DemoDroneAI : EnemyAI
{
	private static readonly int HasTargetHash = Animator.StringToHash("HasTarget");
	[Header("States")]
	public DemoDronePatrolState patrolState;
	public DemoDroneAttackState attackState;

	[SerializeField] Animator animator;
	protected override void Awake()
	{
		base.Awake();

		stateMachine = new();

		patrolState = new(this);
		attackState = new(this);

		stateMachine.Initialize(patrolState);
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
		return 0;
	}

	public bool HasTarget()
	{
		bool hasTarget = target != null;
		animator.SetBool(HasTargetHash, hasTarget);
		return hasTarget;

	}
}

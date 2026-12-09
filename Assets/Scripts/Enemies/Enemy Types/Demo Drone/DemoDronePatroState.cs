using UnityEngine;

[System.Serializable]
public class DemoDronePatrolState : IState
{
	private DemoDroneAI droneAI;

	private float start, leftBound, rightBound, curDestination;     // when patrolling, 

	public DemoDronePatrolState(DemoDroneAI droneAI)
	{
		this.droneAI = droneAI;
	}

	public void Enter()
	{
		// 
		//Debug.Log("[DemoDronePatrolState] entering Patrol State");
		start = droneAI.transform.position.x;
		ComputeBounds();

		// randomly go left or right
		SetDestinationX(Random.value < 0.5f ? leftBound : rightBound);
	}

	public void Exit()
	{
		// 
		//Debug.Log("[DemoDronePatrolState] leaving Patrol State");
	}

	public void FixedUpdate()
	{

	}

	public void Update()
	{
		if (droneAI.HasTarget())
		{
			droneAI.stateMachine.ChangeState(droneAI.attackState);
		}
		else
		{
			droneAI.MoveTowardsPoint(new(curDestination, droneAI.transform.position.y));
			CheckIfChangeDestination(droneAI.transform.position.x);

		}

		droneAI.MaintainHeight();
	}

	private void ComputeBounds()
	{
		leftBound = start - droneAI.GetPatrolRadius();
		rightBound = start + droneAI.GetPatrolRadius();
	}

	private void SetDestinationX(float xValue)
	{
		curDestination = xValue;
	}

	private void CheckIfChangeDestination(float curX)
	{
		// //Debug.Log($"[DemoDronePatrolState] curX: {curX}; left: {leftBound}; right {rightBound} ");
		if (Mathf.Abs(curX - leftBound) < 1f)
		{
			// go right
			SetDestinationX(rightBound);
			//Debug.Log($"[DemoDronePatrolState] setting destination to right");
		}
		else if (Mathf.Abs(curX - rightBound) < 1f)
		{
			SetDestinationX(leftBound);
			//Debug.Log($"[DemoDronePatrolState] setting destination to left");
		}
		else
		{
			// //Debug.Log("");
		}
	}
}

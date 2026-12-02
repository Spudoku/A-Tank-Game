using UnityEngine;

[System.Serializable]
public class DemoDronePatrolState : IState
{
	private DemoDroneAI droneAI;

	public DemoDronePatrolState(DemoDroneAI droneAI)
	{
		this.droneAI = droneAI;
	}

	public void Enter()
	{
		// 
		Debug.Log("[DemoDronePatrolState] entering Patrol State");
	}

	public void Exit()
	{
		// 
		Debug.Log("[DemoDronePatrolState] leaving Patrol State");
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
			droneAI.StopMovingHoriz();
		}

		droneAI.MaintainHeight();
	}
}

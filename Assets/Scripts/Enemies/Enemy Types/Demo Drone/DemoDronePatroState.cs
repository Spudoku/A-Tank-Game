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
	}

	public void Exit()
	{
		// 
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

		}

	}
}

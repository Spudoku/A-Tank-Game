using UnityEngine;

[System.Serializable]
public class DemoDroneAttackState : IState
{
	private DemoDroneAI droneAI;

	public DemoDroneAttackState(DemoDroneAI droneAI)
	{
		this.droneAI = droneAI;
	}
	public void Enter()
	{

	}

	public void Exit()
	{

	}

	public void FixedUpdate()
	{

	}

	public void Update()
	{
		if (!droneAI.HasTarget())
		{
			droneAI.stateMachine.ChangeState(droneAI.attackState);
		}
		else
		{

		}
	}
}

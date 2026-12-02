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
		Debug.Log("[DemoDroneAttackState] entering Attack State");
	}

	public void Exit()
	{
		Debug.Log("[DemoDroneAttackState] leaving Attack State");
	}

	public void FixedUpdate()
	{

	}

	public void Update()
	{
		if (!droneAI.HasTarget())
		{
			// begin to "engage" the target
			droneAI.stateMachine.ChangeState(droneAI.patrolState);
		}
		else
		{
			droneAI.MoveTowardsPoint(droneAI.GetTargetLocation().position);
		}

		droneAI.MaintainHeight();
	}
}

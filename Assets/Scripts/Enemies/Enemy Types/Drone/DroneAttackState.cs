using UnityEngine;

[System.Serializable]
public class DroneAttackState : IState
{
	private DroneAI droneAI;

	public DroneAttackState(DroneAI droneAI)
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
			float horizDistance = droneAI.MoveTowardsPoint(droneAI.GetTargetLocation().position);

			if (horizDistance < DroneStats.DRONE_ATTACK_TOLERANCE)
			{
				droneAI.TryAttack();
			}
		}

		droneAI.MaintainHeight();
	}
}

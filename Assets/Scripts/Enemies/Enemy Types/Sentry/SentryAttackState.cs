using UnityEngine;

[System.Serializable]
public class SentryAttackState : IState
{
	private Sentry sentryAI;

	public SentryAttackState(Sentry sentry)
	{
		sentryAI = sentry;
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
		// rotate between bounds
		if (!sentryAI.HasTarget())
		{
			sentryAI.stateMachine.ChangeState(sentryAI.patrolState);
		}
		else
		{
			sentryAI.EngageCurrentTarget();
		}
	}
}

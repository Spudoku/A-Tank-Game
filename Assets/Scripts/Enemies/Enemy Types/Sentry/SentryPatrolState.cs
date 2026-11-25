using UnityEngine;

[System.Serializable]
public class SentryPatrolState : IState
{
	Sentry sentryAI;

	public SentryPatrolState(Sentry sentry)
	{
		sentryAI = sentry;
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
		// rotate between bounds
		if (sentryAI.HasTarget())
		{
			sentryAI.stateMachine.ChangeState(sentryAI.attackState);
		}
		else
		{
			sentryAI.IdleRotation();
		}

	}
}

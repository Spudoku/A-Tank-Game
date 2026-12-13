using UnityEngine;

public class StateMachine
{

	public IState CurrentState { get; private set; }
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	public virtual void Initialize(IState startingState)
	{
		CurrentState = startingState;
		CurrentState?.Enter();

	}

	public virtual void ChangeState(IState newState)
	{
		CurrentState?.Exit();
		CurrentState = newState;
		CurrentState?.Enter();
	}

	// Update is called once per frame
	public virtual void Update()
	{
		CurrentState?.Update();
	}

	public virtual void FixedUpdate()
	{
		CurrentState?.FixedUpdate();
	}
}

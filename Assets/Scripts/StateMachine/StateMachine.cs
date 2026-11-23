using UnityEngine;

public class StateMachine : MonoBehaviour
{

	public IState CurrentState { get; private set; }
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	protected virtual void Initialize(IState startingState)
	{
		CurrentState = startingState;
		CurrentState?.Enter();

	}

	protected virtual void ChangeState(IState newState)
	{
		CurrentState?.Exit();
		CurrentState = newState;
		CurrentState?.Enter();
	}

	// Update is called once per frame
	protected virtual void Update()
	{
		CurrentState.Update();
	}
}

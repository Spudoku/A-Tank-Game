

using UnityEngine;


public interface IState
{
	void Enter(); // code to execute when entering this state	
	void Update();  // code to execute each frame

	void Exit();    // when exiting this state

	void FixedUpdate();
}

using System.Collections.Generic;
using UnityEngine;

public class TrajectoryAimer : MonoBehaviour
{
	[SerializeField] GameObject pointer;    // object that shows a point in trajectory
	[SerializeField] int steps = 20;             // number of objects shown. Should be relatively low (~10-15)
	[SerializeField] float interval = 0.2f;        // time interval between steps, in seconds


	private List<GameObject> pointers = new();

	public bool isVisible;

	void Start()
	{
		isVisible = true;

		float scale = 0.5f;

		// create pointer objects
		for (int i = 0; i < steps; i++)
		{
			GameObject newPointer = Instantiate(pointer, transform);
			pointer.transform.localScale = new(scale, scale);
			scale *= 0.9f;
			pointers.Add(newPointer);
		}
	}

	void Update()
	{
		// change visibility of each pointer
		foreach (GameObject p in pointers)
		{
			p.SetActive(isVisible);
		}
	}


	// calculate predicted trajectory given an initial starting speed
	public void CalcTrajectory(Vector2 start, float mass, float force, Vector2 dir)
	{
		Vector2 traj = dir.normalized * (force / mass);
		// V0 = traj
		float x = traj.x;
		float y = traj.y;
		float speed = traj.magnitude;
		float theta = Mathf.Atan2(y, x);

		float t = 0.0001f;

		// position the pointer objects based on a time interval
		for (int i = 0; i < pointers.Count; i++)
		{
			// calculate predicted position
			GameObject p = pointers[i];
			float px = speed * Mathf.Cos(theta) * t + start.x;
			float py = speed * Mathf.Sin(theta) * t + 0.5f * Physics.gravity.y * t * t + start.y;

			p.transform.position = new(px, py);

			t += interval;
		}
	}

}

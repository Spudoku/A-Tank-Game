
using System;
using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

// Designed to work for both the player character and 
// NPCs
public class TurretGeneric : MonoBehaviour
{
	// [SerializeField] Transform parent;

	public enum RelativeTo
	{
		parentTransformUP,
		parentTransformRight,
		Vector2UP,
	}

	[SerializeField] RelativeTo rotateRelative;

	[Header("Debug")]

	[SerializeField] Vector3 relative;


	[SerializeField] float maxRelativeRotation = 90f;
	float rotationSpeed;


	[SerializeField] float targetAngle;
	[SerializeField] float actualAngle;




	// Update is called once per frame
	void Update()
	{
		if (rotateRelative == RelativeTo.parentTransformUP)
		{
			relative = transform.parent.up;
		}
		else if (rotateRelative == RelativeTo.parentTransformRight)
		{
			relative = transform.parent.right;
		}
		else
		{
			relative = Vector2.up;
		}

	}

	public void LookAtPoint(Vector3 point)
	{

		Vector2 target = (point - transform.position).normalized;
		targetAngle = Vector2.SignedAngle(relative, target);
		float clampedAngle = Mathf.Clamp(targetAngle, -maxRelativeRotation, maxRelativeRotation);
		actualAngle = clampedAngle;
		Quaternion rotation = Quaternion.Euler(0, 0, clampedAngle);
		transform.right = rotation * relative;

	}

	public float RotateTowardsDir(Vector2 dir)
	{
		// get current angle of turret
		Vector2 currentDir = transform.right;

		// get angle of dir vector
		float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

		// compare "relative" vector (usually transform.parent.up)
		float delta = Vector2.SignedAngle(relative, Vector2.right);


		// Debug.Log($"[TurretGeneric.RotateTowardsDir] currentDir: {currentDir}; target dir: {dir}; angle: {angle}; delta: {delta}");
		// clamp
		float clampedAngle = Mathf.Clamp(angle, -maxRelativeRotation - delta, maxRelativeRotation - delta);

		Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, clampedAngle));

		transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Mathf.Deg2Rad * rotationSpeed * Time.deltaTime);

		float curAngle = Mathf.Atan2(transform.right.y, transform.right.x) * Mathf.Rad2Deg;
		// Debug.Log($"[TurretGeneric.RotateTowardsDir] new angle: {curAngle}; relative to relativeRotation: {curAngle + delta}; angle was {angle}");
		return Mathf.Abs(curAngle - angle);
	}


	public void InitializeStats(float maxRelativeRotation, float rotationSpeed, RelativeTo rotateRelative)
	{
		this.maxRelativeRotation = maxRelativeRotation;
		this.rotateRelative = rotateRelative;
		this.rotationSpeed = rotationSpeed;
	}




}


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
		if (dir.sqrMagnitude < 0.0001f || relative.sqrMagnitude < 0.0001f)
		{
			return 0f;
		}



		Vector2 normalizedDir = dir.normalized;
		Vector2 baseDir = ((Vector2)relative).normalized;

		// Angle from the `relative` baseline to `dir`, clamped symmetrically around `relative`
		float angle = Vector2.SignedAngle(baseDir, normalizedDir);
		float clampedAngle = Mathf.Clamp(angle, -maxRelativeRotation, maxRelativeRotation);


		// Convert the clamped relative angle into a world-space target direction
		Vector2 clampedTargetDir = (Quaternion.Euler(0f, 0f, clampedAngle) * baseDir).normalized;

		// Rotate `transform.right` toward `clampedTargetDir`
		float angleToTarget = Vector2.SignedAngle(transform.right, clampedTargetDir);
		float maxStep = rotationSpeed * Time.deltaTime;
		float step = Mathf.Sign(angleToTarget) * Mathf.Min(Mathf.Abs(angleToTarget), maxStep);


		transform.Rotate(0f, 0f, step);

		targetAngle = angle;
		actualAngle = Vector2.SignedAngle(baseDir, transform.right);

		// return difference between angleToTarget and the amount rotated (?)
		Debug.Log($"[TurretGeneric.RotateTowardsDir] angleToTarget: {angleToTarget}; step: {step}; Mathf.Abs(angleToTarget - step): {Mathf.Abs(angleToTarget - step)}");
		return Mathf.Abs(angleToTarget - step);

	}


	public void InitializeStats(float maxRelativeRotation, float rotationSpeed, RelativeTo rotateRelative)
	{
		this.maxRelativeRotation = maxRelativeRotation;
		this.rotateRelative = rotateRelative;
		this.rotationSpeed = rotationSpeed;
	}




}

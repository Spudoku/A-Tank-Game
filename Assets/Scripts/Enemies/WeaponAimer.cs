using System;
using System.Data.Common;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAimer : MonoBehaviour
{
	// calculate a trajectory to hit targetPosition with a weapon

	// calculate a trajectory to hit targetPosition with a weapon
	public static Vector2? GetTrajectory(Vector2 startingPosition, Vector2 targetPosition, Weapon weapon, bool preferHigh = true)
	{
		if (weapon == null)
		{
			return null;
		}

		GameObject weaponGO = weapon.projectile;
		Projectile projectile = weaponGO.GetComponent<Projectile>();

		if (projectile == null)
		{
			return null;
		}

		Rigidbody2D rb = weaponGO.GetComponent<Rigidbody2D>();
		float force = weapon.defaultForce;
		float mass = rb.mass;
		float projSpeed = force / mass;

		float speedSqr = projSpeed * projSpeed;
		float gravity = Mathf.Abs(Physics.gravity.y);

		// 1. Separate raw directional dx from absolute distance dx
		float rawDx = targetPosition.x - startingPosition.x;
		float dx = Mathf.Abs(rawDx);
		float dy = targetPosition.y - startingPosition.y;

		if (dx < 0.001f)
		{
			dx = 0.001f; // prevent division by zero
		}

		float a = gravity * dx * dx / (2 * speedSqr);
		float b = dx;
		float c = dy + a;

		// 2. Discriminant calculation using absolute dx
		float discriminant = speedSqr * speedSqr - gravity * ((gravity * dx * dx) + (2 * dy * speedSqr));

		if (discriminant < 0)
		{
			return null; // Target is out of range
		}

		float sqrt = Mathf.Sqrt(discriminant);

		// 3. Atan calculations always use positive absolute dx
		float low = Mathf.Atan((speedSqr - sqrt) / (gravity * dx));
		float high = Mathf.Atan((speedSqr + sqrt) / (gravity * dx));

		// 4. Choose arc (keeping your preference for lobbing / high arc when needed)
		float theta;
		if (dy >= 0)
		{
			theta = Mathf.Min(low, high);
		}
		else
		{
			theta = preferHigh ? Mathf.Max(low, high) : Mathf.Min(low, high); // Lob shot for targets below
		}

		// 5. Calculate velocities assuming rightward movement, then mirror if rawDx is leftward
		float vx = Mathf.Cos(theta) * projSpeed;
		if (rawDx < 0)
		{
			vx = -vx;
		}

		float vy = Mathf.Sin(theta) * projSpeed;

		return new Vector2(vx, vy);
	}



	// solve equation (t * vb)^2 = ||d + t*vt||^2
	public static Vector2? CalcFuturePoint(Vector2 startingPos, Rigidbody2D target, float weaponSpeed)
	{
		Vector2 tVel = target.linearVelocity;   // target's velocity

		float tSpeed = tVel.magnitude;          // target's speed

		Vector2 tposi = target.position;        // targets initial position

		float distance = Vector2.Distance(startingPos, tposi);

		float cosTheta = Vector3.Dot(Vector3.Normalize(startingPos - tposi), Vector3.Normalize(tVel));  // cosine of angle between target velocity vector and vector from target to bullet



		// Setting up the quadratic equation

		float a = (weaponSpeed * weaponSpeed) - (tSpeed * tSpeed);

		float b = 2 * distance * tSpeed * cosTheta;

		float c = distance * distance * -1;

		// calculating possible values for t with quadratic formula
		float t1 = ((b * -1f) + Mathf.Pow(Mathf.Pow(b, 2) - (4f * a * c), 0.5f)) * Mathf.Pow(2 * a, -1);
		float t2 = ((b * -1f) - Mathf.Pow(Mathf.Pow(b, 2) - (4f * a * c), 0.5f)) * Mathf.Pow(2 * a, -1);
		float t;

		// validating t values
		if (t1 > 0 && t2 > 0)
		{
			t = Mathf.Min(t1, t2);
		}
		else
		{
			if (t1 <= 0f)
			{
				t = t2;
			}
			else if (t2 <= 0f)
			{
				t = t1;
			}
			else
			{
				// fallback value; should not need to be used
				t = 0f;
			}
		}

		Vector2 vB = tVel + ((tposi - startingPos) / t);

		return vB.normalized;
	}
}

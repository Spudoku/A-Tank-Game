using System;
using System.Data.Common;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAimer : MonoBehaviour
{
    // calculate a trajectory to hit targetPosition with a weapon

    // calculate a trajectory to hit targetPosition with a weapon
    public static Vector2? GetTrajectory(Vector2 startingPosition, Vector2 targetPosition, Weapon weapon)
    {
        if (weapon == null)
        {
            return null;
        }

        GameObject weaponGO = weapon.projectile;
        Projectile projectile = weaponGO.GetComponent<Projectile>();

        if (projectile == null)
        {
            Debug.LogError("[WeaponAimer.GetTrajectory] projectile is null!");
            return null;
        }

        Rigidbody2D rb = weaponGO.GetComponent<Rigidbody2D>();
        float force = weapon.defaultForce;
        float mass = rb.mass;
        float projSpeed = force / mass;


        float speedSqr = projSpeed * projSpeed;
        float gravity = Mathf.Abs(Physics.gravity.y);


        float dx = targetPosition.x - startingPosition.x;
        float dy = targetPosition.y - startingPosition.y;

        float a = gravity * dx * dx / (2 * speedSqr);

        float b = dx;

        float c = dy + a;

        float discriminant = speedSqr * speedSqr - gravity * ((gravity * dx * dx) + (2 * dy * speedSqr));

        if (discriminant < 0)
        {
            return null;
        }

        float sqrt = Mathf.Sqrt(discriminant);

        float low = Mathf.Atan((-speedSqr - sqrt) / (gravity * dx));
        float high = Mathf.Atan((-speedSqr + sqrt) / (gravity * dx));

        Debug.Log($"[WeaponAimer.GetTrajectory] dy:{dy}; low: {low * Mathf.Rad2Deg}; high: {high * Mathf.Rad2Deg}");
        float theta = low;
        if (dy >= 0)
        {
            theta = Mathf.Min(low, high);
        }
        else
        {
            theta = Mathf.Max(low, high);
        }



        float vx = Mathf.Cos(theta) * projSpeed;

        if (dx < 0)
        {
            vx = -vx;
        }
        float vy = Mathf.Abs(Mathf.Sin(theta) * projSpeed);



        Vector2 vector = new Vector2(vx, vy);
        Debug.Log($"[WeaponAimer.GetTrajectory] returning {vector}");
        return vector;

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

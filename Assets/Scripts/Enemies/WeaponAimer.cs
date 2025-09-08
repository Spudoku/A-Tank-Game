using System;
using System.Data.Common;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class WeaponAimer : MonoBehaviour
{
    // calculate a trajectory to hit targetPosition with a weapon
    public static Vector2? GetTrajectory(Vector2 startingPosition, Vector2 targetPosition, Weapon weapon)
    {
        if (weapon == null)
        {
            return null;
        }

        GameObject weaponGO = weapon.projectile;
        Projectile projectile = weaponGO.GetComponent<Projectile>();
        Rigidbody2D rb = weaponGO.GetComponent<Rigidbody2D>();
        float force = weapon.defaultForce;
        float mass = rb.mass;
        float projSpeed = force / mass;

        if (projectile == null)
        {
            Debug.LogError("[WeaponAimer.GetTrajectory] projectile is null!");
            return null;
        }

        float dx = targetPosition.x - startingPosition.x;
        float dy = targetPosition.y - startingPosition.y;
        float gravity = Physics2D.gravity.y;

        float speedSquared = projSpeed * projSpeed;
        float a = (0.5f * gravity * dx * dx) / speedSquared;
        float b = -dx;
        float c = dy + a;

        float discriminant = b * b - 4 * a * c;
        if (discriminant < 0)
        {
            Debug.Log($"[WeaponAimer.GetTrajectory] discriminant {discriminant} < 0; returning null!");
            return null;
        }

        float tanThetaLow = (-b - Mathf.Sqrt(discriminant)) / (2 * a);
        float tanThetaHigh = (-b + Mathf.Sqrt(discriminant)) / (2 * a);

        float tanTheta = tanThetaLow;

        float vx = Mathf.Sqrt(speedSquared / (1 + tanTheta * tanTheta));
        if (dx < 0)
        {
            vx = -vx;
        }
        float vy = vx * tanTheta;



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

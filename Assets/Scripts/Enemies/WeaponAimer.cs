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
            return null;
        }

        Vector2? futurePoint = CalcFuturePoint(startingPosition, rb, projSpeed);

        if (futurePoint == null)
        {
            return null;
        }


        return null;

    }

    public static Vector2? GetTrajectory(Vector2 startingPosition, Rigidbody2D target, Weapon weapon)
    {
        // get velocity of 
        return null;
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

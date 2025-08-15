using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Drone : Enemy
{
    [SerializeField] private float curAltitude;

    private Rigidbody2D rb;

    Vector2 moveVel;
    [Header("Debug")]
    [SerializeField] float horizDistance;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    protected override void Update()
    {
        base.Update();

    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        curAltitude = los.DistanceUntilObject(transform.position, -transform.up);
        Move();
    }

    protected override void Move()
    {
        float targetXVel = DecideHorizontalMovement() * stats.maxSpeed;
        float targetYVel = DecideVerticalMovement() * stats.maxSpeed;
        Debug.Log($"[Drone.Move] target velocity: {new Vector2(targetXVel, targetYVel)}");
        if (Mathf.Abs(targetXVel) > 0)
        {
            moveVel = Vector2.Lerp(moveVel, new(targetXVel, targetYVel), stats.acceleration * Time.fixedDeltaTime);
        }
        else
        {
            moveVel = Vector2.Lerp(moveVel, Vector2.zero, stats.deceleration * Time.fixedDeltaTime);
        }
        rb.linearVelocity = moveVel;
    }

    protected float DecideVerticalMovement()
    {
        // Check reasons to go up (low altitude)

        // Check reasons to go down (high altitude)
        return 0;
    }


    // return -1, 1 or 0
    protected float DecideHorizontalMovement()
    {
        // Distance to target
        if (target != null)
        {
            horizDistance = target.transform.position.x - transform.position.x;
            return Mathf.Sign(horizDistance);
        }
        return 0;
    }
}

using System.Collections;

using UnityEngine;

public class TankController : EnemyController
{








    [Header("Turret")]
    [SerializeField] private TurretGeneric turret;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Awake()
    {
        base.Awake();

    }

    protected override void Update()
    {
        base.Update();
        ControlTurret();




    }

    // Update is called once per frame
    override protected void FixedUpdate()
    {
        base.FixedUpdate();

        IsGrounded();
        if (rectifyTimer < stats.rectifyCooldown)
        {
            // Debug.Log($"[PlayerController.FixedUpdate] transform.right: {transform.right}");
            if (isGrounded)
            {
                Move(stats.groundAcceleration, stats.groundDeceleration, movement);
            }
            else
            {

                Move(stats.airAcceleration, stats.airDeceleration, movement);

                AirRotation(movement.x, stats.airRotationAcceleration, stats.airRotationDamp);
            }
        }



    }

    #region Movement
    private void Move(float acceleration, float deceleration, Vector2 moveInput)
    {
        Vector2 slopeDirection = Vector2.Perpendicular(-transform.up).normalized;

        // Debug.Log($"[PlayerController.Move] slopeDirection: {slopeDirection}");
        if (moveInput != Vector2.zero)
        {
            // Debug.Log(groundHit.collider.gameObject);

            // Debug.DrawLine(transform.position, (Vector2)transform.position + slopeDirection, Color.red, 200f);


            float targetXVel = moveInput.x * stats.maxSpeed;
            Vector2 targetSlopeVelocity = slopeDirection * targetXVel;


            moveVel = Vector2.Lerp(moveVel, targetSlopeVelocity, acceleration * Time.fixedDeltaTime);
            // rb.linearVelocity = new Vector2(moveVel.x, moveVel.y);
            rb.linearVelocity = new(moveVel.x, rb.linearVelocity.y);
            targetVelocity = targetSlopeVelocity;
            targetSpeed = targetVelocity.magnitude;
        }
        else
        {

            moveVel = Vector2.Lerp(moveVel, Vector2.zero, deceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(moveVel.x, rb.linearVelocity.y);
        }

    }


    private void AirRotation(float direction, float rotationSpeed, float rotationDamp)
    {
        // TODO: fix air rotation by applying angular velocity
        if (direction == 0f)
        {
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0f, rotationDamp * Time.fixedDeltaTime * Mathf.Deg2Rad);
        }
        else
        {
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, -Mathf.Sign(direction) * stats.maxAirRotation, rotationSpeed * Time.fixedDeltaTime * Mathf.Deg2Rad);
        }

    }


    public IEnumerator Rectify()
    {
        rb.linearVelocity = new();
        rb.angularVelocity = new();

        rectifyTimer = stats.rectifyCooldown + stats.rectifyTime;
        float elapsedTime = 0f;

        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = Quaternion.identity;
        Vector2 startPos = transform.position;
        Vector2 endPos = new(transform.position.x, transform.position.y + 0.5f);

        while (elapsedTime < stats.rectifyTime)
        {
            transform.SetPositionAndRotation(Vector2.Lerp(startPos, endPos, elapsedTime / stats.rectifyTime), Quaternion.Lerp(startRotation, targetRotation, elapsedTime / stats.rectifyTime));
            rb.linearVelocity = new();
            elapsedTime += Time.deltaTime;
            yield return null;
        }


    }

    #endregion


    #region Inventory

    #endregion

    #region Turret
    private void ControlTurret()
    {
        // Control Turret
        if (turret != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(aimPoint);


            Vector3 localMousePos = transform.InverseTransformPoint(mousePos);
            turret.LookAtPoint(mousePos);
        }
    }
    #endregion
}
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    [SerializeField] private Collider2D tracksColl;

    private Rigidbody2D rb;
    private Vector2 moveVel;

    [SerializeField] private bool isGrounded;

    private RaycastHit2D groundHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = stats.gravityScale;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        IsGrounded();
        Debug.Log($"[PlayerController.FixedUpdate] transform.right: {transform.right}");
        if (isGrounded)
        {
            Move(stats.groundAcceleration, stats.groundDeceleration, InputManager.Movement);
        }
        else
        {

            Move(stats.airAcceleration, stats.airDeceleration, InputManager.Movement);
        }


    }

    private void Move(float acceleration, float deceleration, Vector2 moveInput)
    {
        if (moveInput != Vector2.zero)
        {
            Vector2 targetVel = new Vector2(moveInput.x, 0) * acceleration;
            moveVel = Vector2.Lerp(moveVel, targetVel, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(moveVel.x, rb.linearVelocity.y);
        }
        else
        {

            moveVel = Vector2.Lerp(moveVel, Vector2.zero, deceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(moveVel.x, rb.linearVelocity.y);
        }

    }

    private void IsGrounded()
    {
        Vector2 boxCastOrigin = new Vector2(tracksColl.bounds.center.x, tracksColl.bounds.min.y);

        Vector2 boxCastSize = new Vector2(tracksColl.bounds.size.x, stats.GroundDetectionRayLength);

        groundHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, -transform.up, stats.GroundDetectionRayLength, stats.GroundLayer);
        Debug.DrawLine(transform.position, transform.position - transform.up, Color.red, 2f);
        Debug.DrawLine(boxCastOrigin, (Vector3)boxCastOrigin - transform.up * stats.GroundDetectionRayLength, Color.green, 2f);

        isGrounded = groundHit.collider != null;
    }
}
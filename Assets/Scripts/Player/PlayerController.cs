using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    [SerializeField] private Collider2D tracksColl;

    private Rigidbody2D rb;
    private Vector2 moveVel;

    [SerializeField] private bool isGrounded;

    [Header("Inventory")]
    [SerializeField] private Inventory inventory;

    [Header("Debug Tools")]
    [SerializeField] float rectifyCooldown = 1f;

    private float rectifyTimer;

    private RaycastHit2D groundHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = stats.gravityScale;
        inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        rectifyTimer -= Time.deltaTime;
        // Debug input
        // TODO: replace debug input
        if (Input.GetKeyDown(KeyCode.Space) && rectifyTimer < 0)
        {
            Rectify();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        IsGrounded();
        // Debug.Log($"[PlayerController.FixedUpdate] transform.right: {transform.right}");
        if (isGrounded)
        {
            Move(stats.groundAcceleration, stats.groundDeceleration, InputManager.Movement);
        }
        else
        {

            Move(stats.airAcceleration, stats.airDeceleration, InputManager.Movement);

            AirRotation(InputManager.Movement.x, stats.airRotation);
        }


    }

    #region Movement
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


    private void AirRotation(float direction, float rotationSpeed)
    {
        if (direction == 0f)
        {
            return;
        }
        transform.Rotate(-Mathf.Sign(direction) * rotationSpeed * Time.fixedDeltaTime * Vector3.forward);
    }

    private void IsGrounded()
    {
        isGrounded = tracksColl.IsTouchingLayers(stats.GroundLayer);
    }

    public void Rectify()
    {
        rectifyTimer = rectifyCooldown;
        transform.SetPositionAndRotation(new(transform.position.x, transform.position.y + 0.5f), new Quaternion());
        rb.linearVelocity = new();
    }

    #endregion

    #region Inventory

    #endregion
}
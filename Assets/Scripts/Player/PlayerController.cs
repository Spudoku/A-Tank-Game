using System.Collections;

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

    [SerializeField] private float rectifyTimer;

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
            StartCoroutine(Rectify());
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        IsGrounded();
        if (rectifyTimer < stats.rectifyCooldown)
        {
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

    public IEnumerator Rectify()
    {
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
}
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] protected EnemyStats stats;

    [SerializeField] protected Collider2D footColl;

    protected Rigidbody2D rb;
    protected Vector2 moveVel;

    [SerializeField] protected bool isGrounded;

    [Header("Inventory")]
    [SerializeField] protected Inventory inventory;

    [Header("Debug Tools")]

    [SerializeField] protected float rectifyTimer;


    [SerializeField] protected Vector2 velocity;
    [SerializeField] protected float rotationVelocity;
    [SerializeField] protected float speed;

    [SerializeField] protected Vector2 targetVelocity;
    [SerializeField] protected float targetSpeed;


    [SerializeField] protected Vector2 forward;
    [SerializeField] protected float forwardMag;



    protected RaycastHit2D groundHit;

    [Header("AI-accessible")]
    [SerializeField] protected Vector2 movement;
    [SerializeField] protected Vector2 aimPoint;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = stats.gravityScale;
        inventory = GetComponent<Inventory>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        rectifyTimer -= Time.deltaTime;
    }

    protected virtual void FixedUpdate()
    {
        velocity = rb.linearVelocity;
        speed = velocity.magnitude;
        forward = transform.right;
        forwardMag = forward.magnitude;
        rotationVelocity = rb.angularVelocity;
    }

    protected virtual void IsGrounded()
    {
        isGrounded = footColl.IsTouchingLayers(stats.GroundLayer);
    }


}

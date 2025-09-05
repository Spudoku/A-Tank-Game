using UnityEngine;

public class NoFrictionLerp : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] float damping = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float lerpedVelX = Mathf.Lerp(rb.linearVelocity.x, 0, damping * Time.fixedDeltaTime);
        rb.linearVelocity = new(lerpedVelX, rb.linearVelocity.y);
    }
}

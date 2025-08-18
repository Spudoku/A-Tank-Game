using UnityEngine;

// Designed to work for both the player character and 
// NPCs
public class TurretGeneric : MonoBehaviour
{
    // [SerializeField] Transform parent;

    private enum RelativeTo
    {
        parentTransformUP,
        parentTransformRight,
        Vector2UP,
    }

    [SerializeField] RelativeTo rotateRelative;

    [Header("Debug")]
    [SerializeField] Vector2 curLeft;
    [SerializeField] Vector2 curRight;

    [SerializeField] float minRotation = -90f;
    [SerializeField] float maxRotation = 90f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        switch (rotateRelative)
        {
            case RelativeTo.parentTransformUP:
                Debug.DrawLine(transform.position, transform.position + transform.parent.up, Color.red, 1.5f);
                break;
            case RelativeTo.parentTransformRight:
                Debug.DrawLine(transform.position, transform.position + transform.parent.right, Color.red, 1.5f);
                break;
            case RelativeTo.Vector2UP:
                Debug.DrawLine(transform.position, (Vector2)transform.position + Vector2.up, Color.red, 1.5f);
                break;
            default:
                break;
        }
        LookAtMouse();
        VectorAngle(transform.position, transform.position + transform.parent.up, transform.position + transform.parent.up);
    }

    public void LookAtPoint(Vector3 point)
    {

        Vector3 dir = point - transform.localPosition;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Clamp the angle within the defined limits
        float currentLocalAngle = transform.localEulerAngles.z;

        float deltaAngle = Mathf.DeltaAngle(currentLocalAngle, targetAngle);

        float clampedAngle = Mathf.Clamp(currentLocalAngle + deltaAngle, minRotation, maxRotation);

        // Apply the clamped angle to the object's local rotation
        transform.localRotation = Quaternion.Euler(0, 0, clampedAngle);
    }

    void LookAtMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);


        Vector3 localMousePos = transform.parent.InverseTransformPoint(mousePos);
        Vector3 dir = localMousePos - transform.localPosition;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Clamp the angle within the defined limits
        float currentLocalAngle = transform.localEulerAngles.z;

        float deltaAngle = Mathf.DeltaAngle(currentLocalAngle, targetAngle);

        float clampedAngle = Mathf.Clamp(currentLocalAngle + deltaAngle, minRotation, maxRotation);

        // Apply the clamped angle to the object's local rotation
        transform.localRotation = Quaternion.Euler(0, 0, clampedAngle);


    }

    // Return the smallest angle between two vectors given an anchor point
    // anchor: a point to "rotate around"
    // a and b: positions in WORLD space, NOT relative to 
    private float VectorAngle(Vector2 anchor, Vector2 a, Vector2 b)
    {
        Vector2 normalizedA = (a - anchor).normalized;
        Vector2 normalizedB = (b - anchor).normalized;
        Debug.DrawLine(anchor, normalizedA, Color.green, 3f);
        Debug.DrawLine(anchor, normalizedB, Color.cyan, 3f);
        return 0;
    }




}

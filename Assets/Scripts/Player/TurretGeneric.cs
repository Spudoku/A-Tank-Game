
using UnityEngine;
using UnityEngine.Animations;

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

    [SerializeField] float relativeAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // switch (rotateRelative)
        // {
        //     case RelativeTo.parentTransformUP:
        //         Debug.DrawLine(transform.position, transform.position + transform.parent.up, Color.red, 1.5f);
        //         break;
        //     case RelativeTo.parentTransformRight:
        //         Debug.DrawLine(transform.position, transform.position + transform.parent.right, Color.red, 1.5f);
        //         break;
        //     case RelativeTo.Vector2UP:
        //         Debug.DrawLine(transform.position, (Vector2)transform.position + Vector2.up, Color.red, 1.5f);
        //         break;
        //     default:
        //         break;
        // }
        LookAtMouse();
        Debug.DrawLine(transform.position, transform.position + transform.right, Color.white, 5f);
        Debug.DrawLine(transform.position, transform.position + transform.parent.up, Color.white, 5f);
        relativeAngle = VectorAngle(transform.position, transform.position + transform.right, transform.position + transform.parent.up);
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

        // imagine lines from vertex anchor to vertex a, anchor to b, and a to b
        float area = TriangleArea(anchor, a, b);

        // calculate h
        float ab = Vector2.Distance(anchor, a);
        float bc = Vector2.Distance(a, b);
        float ca = Vector2.Distance(b, anchor);
        Debug.Log($"[TriangleArea] ab: {ab}; bc: {bc}; ca: {ca}");
        float height = 2 * (area / bc);

        float angle1 = Mathf.Cos(height / ab) * Mathf.Rad2Deg;
        float angle2 = Mathf.Cos(height / ca) * Mathf.Rad2Deg;
        Debug.Log($"[VectorAngle] Area of triangle {anchor}, {a}, {b}: {area}; height: {height}");

        return (angle1 + angle2);
    }

    // calculate area of a triangle with given height
    // uses Heron's Formula
    private float TriangleArea(Vector2 a, Vector2 b, Vector2 c)
    {
        float ab = Vector2.Distance(a, b);
        float bc = Vector2.Distance(b, c);
        float ca = Vector2.Distance(c, a);
        // Debug.Log($"[TriangleArea] ab: {ab}; bc: {bc}; ca: {ca}");
        // Debug.DrawLine(a, b, Color.red, 0.2f);
        // Debug.DrawLine(b, c, Color.blue, 0.2f);
        // Debug.DrawLine(c, a, Color.green, 0.2f);

        return 0.25f * Mathf.Sqrt(ab + bc + ca) * Mathf.Sqrt(-ab + bc + ca) * Mathf.Sqrt(ab - bc + ca) * Mathf.Sqrt(ab + bc - ca);
    }




}

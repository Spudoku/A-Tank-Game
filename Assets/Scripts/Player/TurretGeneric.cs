
using System;

using Unity.VisualScripting;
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

    [SerializeField] Vector3 relative;
    [SerializeField] Vector2 curLeft;
    [SerializeField] Vector2 curRight;

    [SerializeField] float minRotation = -90f;
    [SerializeField] float maxRotation = 90f;

    [SerializeField] float maxRelativeRotation = 90f;

    [SerializeField] Vector2 leftBound;
    [SerializeField] Vector2 rightBound;

    [SerializeField] float relativeAngle;

    [SerializeField] Vector2 targetPoint;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (rotateRelative == RelativeTo.parentTransformUP)
        {
            relative = transform.parent.up;
        }
        else if (rotateRelative == RelativeTo.parentTransformRight)
        {
            relative = transform.parent.right;
        }
        else
        {
            relative = Vector2.up;
        }
        // LookAtMouse();
        // Debug.DrawLine(transform.position, transform.position + transform.right, Color.white, 5f);
        // Debug.DrawLine(transform.position, transform.position + transform.parent.up, Color.white, 5f);
        relativeAngle = VectorAngle(transform.position, transform.position + transform.right, transform.position + transform.parent.up);
    }

    public void LookAtPoint(Vector3 point)
    {
        float targetAngle = VectorAngle(transform.position, transform.position + relative, point);
        leftBound = RotateVector(transform.localPosition, transform.localPosition + relative, -maxRelativeRotation) + (Vector2)transform.position;
        rightBound = RotateVector(transform.localPosition, transform.localPosition + relative, maxRelativeRotation) + (Vector2)transform.position;
        Debug.DrawLine(transform.position, (Vector2)transform.position + leftBound, Color.red, 2f);
        Debug.DrawLine(transform.position, (Vector2)transform.position + rightBound, Color.blue, 2f);

        // Vector3 dir = point - transform.localPosition;
        // float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        // transform.localRotation = Quaternion.Euler(0, 0, angle);
        targetPoint = RotateVector(transform.position, transform.position + relative, targetAngle);
        transform.right = (Vector2)relative + targetPoint;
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
        float bc = Vector2.Distance(a, b);  // the important one
        float ca = Vector2.Distance(b, anchor);

        float numerator = (ab * ab) + (ca * ca) - (bc * bc);
        float denom = 2 * ab * ca;
        return Mathf.Acos(numerator / denom) * Mathf.Rad2Deg;
    }

    // return location of vertex of vector if rotated by angle degrees
    private Vector2 RotateVector(Vector2 anchor, Vector2 vector, float degrees)
    {
        float h = Vector2.Distance(anchor, vector);
        float adjacent = Mathf.Cos(degrees * Mathf.Deg2Rad) * h;
        float opposite = Mathf.Sin(degrees * Mathf.Deg2Rad) * h;
        Vector2 rotatedVector = new Vector2(vector.x + opposite, vector.y + adjacent);

        // Debug.DrawLine();
        return rotatedVector;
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

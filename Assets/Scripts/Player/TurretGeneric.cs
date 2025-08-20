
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


    [SerializeField] float targetAngle;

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

    }

    public void LookAtPoint(Vector3 point)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, maxRelativeRotation);
        Vector3 leftBound = rotation * relative;
        rotation = Quaternion.Euler(0, 0, -maxRelativeRotation);
        Vector3 rightBound = rotation * relative;
        Debug.DrawLine(transform.position, transform.position + (leftBound * 100), Color.red, 2f);
        Debug.DrawLine(transform.position, transform.position + (rightBound * 100), Color.blue, 2f);

        targetAngle = VectorAngle(transform.position, transform.position + relative, transform.position + point);
        targetPoint = point;
        // Debug.Log($"[TurretGeneric.LookAtPoint] rotatedRelative: {rotatedRelative}");
    }

    // Return the smallest angle between two vectors given an anchor point
    // anchor: a point to "rotate around"
    // a and b: positions in WORLD space, NOT relative to 
    private float VectorAngle(Vector2 anchor, Vector2 a, Vector2 b)
    {
        Vector2 vA = a - anchor;
        Vector2 vB = b - anchor;
        Debug.DrawLine(anchor, a, Color.cyan, 2f);
        Debug.DrawLine(anchor, b, Color.magenta, 2f);

        float dotProduct = Vector2.Dot(vA.normalized, vB.normalized);
        float angleMagnitude = Mathf.Acos(dotProduct) * Mathf.Rad2Deg;

        // If the cross product is negative, the rotation is clockwise.
        float crossProduct = (vA.x * vB.y) - (vA.y * vB.x);

        if (crossProduct < 0)
        {
            return -angleMagnitude;
        }
        return angleMagnitude;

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

    void LookAtMouse()
    {


    }






}

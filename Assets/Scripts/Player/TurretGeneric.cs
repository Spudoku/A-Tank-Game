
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
        Debug.DrawLine(transform.position, transform.position + leftBound, Color.red, 2f);
        Debug.DrawLine(transform.position, transform.position + rightBound, Color.blue, 2f);
        // Debug.Log($"[TurretGeneric.LookAtPoint] rotatedRelative: {rotatedRelative}");
    }

    void LookAtMouse()
    {


    }






}

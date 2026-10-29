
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


    [SerializeField] float maxRelativeRotation = 90f;


    [SerializeField] float targetAngle;
    [SerializeField] float actualAngle;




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

        Vector2 target = (point - transform.position).normalized;
        targetAngle = Vector2.SignedAngle(relative, target);
        float clampedAngle = Mathf.Clamp(targetAngle, -maxRelativeRotation, maxRelativeRotation);
        actualAngle = clampedAngle;
        Quaternion rotation = Quaternion.Euler(0, 0, clampedAngle);
        transform.right = rotation * relative;

    }








}

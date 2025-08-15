using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class SentryTurret : MonoBehaviour
{

    public float minRotation;
    public float maxRotation;

    public float rotationSpeed;

    public void Initialize(float minRot, float maxRot, float rotSpeed)
    {
        minRotation = minRot;
        maxRotation = maxRot;
        rotationSpeed = rotSpeed;

    }

    public void RotateTowards(Transform targetPos)
    {
        Vector3 dir = targetPos.position - transform.position;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Clamp the angle within the defined limits
        float currentLocalAngle = transform.localEulerAngles.z;

        float deltaAngle = currentLocalAngle + Mathf.DeltaAngle(currentLocalAngle, targetAngle);

        float clampedAngle = Mathf.Lerp(currentLocalAngle, deltaAngle, rotationSpeed * Time.deltaTime * Mathf.Deg2Rad);
        Debug.Log($"[SentryTurret.RotateTowards] rotating towards {targetPos.position}; dir is {dir}; targetAngle is {targetAngle}; currentAngle is {currentLocalAngle}");

        // Apply the clamped angle to the object's local rotation
        transform.localRotation = Quaternion.Euler(0, 0, clampedAngle);
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{

    [Header("RigidBody Attributes")]
    public float gravityScale;

    [Header("Rectify Stats")]
    public float rectifyCooldown = 1f;
    public float rectifyTime = 2f;           // time it takes for rectify to finish

    [Header("Movement Stats")]
    [Range(0.1f, 10f)] public float groundAcceleration;
    [Range(0.1f, 50f)] public float groundDeceleration;

    [Range(0.1f, 10f)] public float airAcceleration;
    [Range(0.1f, 50f)] public float airDeceleration;
    [Range(1f, 20f)] public float maxSpeed;

    public float maxAirRotation;
    [Range(0f, 360f)] public float airRotationAcceleration;
    [Range(0f, 360f)] public float airRotationDamp;

    public LayerMask GroundLayer;
    public float GroundDetectionRayLength = 0.02f;
    public float HeadDetectionRayLength = 0.02f;

}

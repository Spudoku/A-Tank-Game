using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{

    [Header("RigidBody Attributes")]
    public float gravityScale;


    [Header("Movement Stats")]
    [Range(0.1f, 10f)] public float groundAcceleration;
    [Range(0.1f, 50f)] public float groundDeceleration;

    [Range(0.1f, 10f)] public float airAcceleration;
    [Range(0.1f, 50f)] public float airDeceleration;
    [Range(1f, 20f)] public float maxSpeed;

    [Range(0f, 90f)] public float airRotation;

    public LayerMask GroundLayer;
    public float GroundDetectionRayLength = 0.02f;
    public float HeadDetectionRayLength = 0.02f;

}

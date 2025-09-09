using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Health and Defense")]
    public float maxHP = 100;
    public float startingHP = 100;

    [Header("AI")]
    public float fovCone = 90f;
    public float sightRange = 20f;
    public bool requireLOS = false;
    public DamageableObject.Team team = DamageableObject.Team.enemy;

    [Header("Weapons")]
    public Weapon primaryWeapon;
    public int primaryAmmo;
    public bool infintePrimaryAmmo = true;

    [Header("RigidBody Attributes")]
    public float gravityScale;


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

    [Header("Rectify Stats")]
    public float rectifyCooldown = 1f;
    public float rectifyTime = 2f;           // time it takes for rectify to finish



}

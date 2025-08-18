using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Health and Defense")]
    public float maxHP = 100;
    public float startingHP = 100;

    [Header("Weapons")]
    public Weapon primaryWeapon;
    public int primaryAmmo;
    public bool infintePrimaryAmmo = true;



    [Header("Movement")]
    public float acceleration = 5f;
    public float maxSpeed = 5f;
    public float deceleration = 20f;

    public float rotationSpeed = 90f;

    public float minRotation = -90f;        // relative to transform.right (I think)
    public float maxRotation = 90f;

    [Header("AI")]
    public float fovCone = 90f;
    public float sightRange = 20f;
    public bool requireLOS = false;
    public DamageableObject.Team team = DamageableObject.Team.enemy;
}

using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{

    [Header("RigidBody Attributes")]
    public float gravityScale;
    public float mass;

    [Header("Movement Stass")]
    [Range(0.1f, 10f)] public float acceleration;
    [Range(1f, 20f)] public float maxSpeed;

}

using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/Object Stats/Drone Stats")]
public class DroneStats : EnemyStats
{
	public static float DEFAULT_FLOAT_HEIGHT = 5f;
	public static float GROUND_DETECT_RAY_LEN = 100f;
	public static float DEFAULT_PATROL_RADIUS = 10f;

	public static float DRONE_ATTACK_TOLERANCE = 2f;        // maximum horizontal distance in units that the Drone
															// will allow itself to start attacking

	[Header("Drone-specific stats")]
	public float targetFloatHeight;

	public LayerMask airborneDetectionLayers;   // layers to help determine how high the Drone is

	public float patrolRadius = DEFAULT_PATROL_RADIUS;


}

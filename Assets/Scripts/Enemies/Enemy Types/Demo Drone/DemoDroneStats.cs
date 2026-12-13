using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/Object Stats/DemoDrone Stats")]
public class DemoDroneStats : EnemyStats
{
	public static float DEFAULT_FLOAT_HEIGHT = 5f;
	public static float GROUND_DETECT_RAY_LEN = 100f;
	public static float DEFAULT_PATROL_RADIUS = 10f;

	[Header("Drone-specific stats")]
	public float targetFloatHeight;

	public LayerMask airborneDetectionLayers;   // layers to help determine how high the Drone is

	public float patrolRadius = DEFAULT_PATROL_RADIUS;
}

using UnityEngine;

[CreateAssetMenu(fileName = "SentryStats", menuName = "Scriptable Objects/SentryStats")]
public class SentryStats : EnemyStats
{
	public static float DEFAULT_ROTATION_SPEED = 90f;       // in case SentryStats isn't the correct type
	public static float DEFAULT_MAX_RELATIVE_ROTATION = 90f;

	public static TurretGeneric.RelativeTo DEFAULT_ROTATION_STYLE = TurretGeneric.RelativeTo.parentTransformUP;

	public static float DEFAULT_AIM_TOLERANCE = 5f;


	[Header("Sentry-specific stats")]
	public float rotationSpeed = DEFAULT_ROTATION_SPEED;   // in degrees/second
	public float maxRelativeRotation = DEFAULT_MAX_RELATIVE_ROTATION;

	public TurretGeneric.RelativeTo rotateRelative = DEFAULT_ROTATION_STYLE;

	public float aimTolerance = DEFAULT_AIM_TOLERANCE;     // how close the rotation of the turret needs to be to the "optimal" rotation
														   // in order to begin firing

}

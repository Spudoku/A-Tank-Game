using UnityEngine;

[CreateAssetMenu(fileName = "SentryStats", menuName = "Scriptable Objects/SentryStats")]
public class SentryStats : EnemyStats
{
	public static float DEFAULT_ROTATION_SPEED = 90f;       // in case SentryStats isn't the correct type
	public static float DEFAULT_MAX_RELATIVE_ROTATION = 90f;

	public static TurretGeneric.RelativeTo DEFAULT_ROTATION_STYLE = TurretGeneric.RelativeTo.parentTransformUP;


	[Header("Sentry-specific stats")]
	public float rotationSpeed = DEFAULT_ROTATION_SPEED;   // in degrees/second
	public float maxRelativeRotation = DEFAULT_MAX_RELATIVE_ROTATION;

	public TurretGeneric.RelativeTo rotateRelative = DEFAULT_ROTATION_STYLE;


}

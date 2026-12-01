using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/Object Stats/DemoDrone Stats")]
public class DemoDroneStats : EnemyStats
{
	[Header("Drone-specific stats")]
	[SerializeField] float targetFloatHeight;

}

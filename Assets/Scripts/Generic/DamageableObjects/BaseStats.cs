using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseStats", menuName = "Scriptable Objects/DameageableObjects/BaseStats")]
public class BaseStats : ScriptableObject
{
	public static float DEFAULT_HP = 100f;
	public static float DEFAULT_HP_REGEN = 0f;


	public float BaseHP = 100f;
	public float BaseHPRegen = 0f;  // hp regenerated per second;

	public Team team = Team.empty;
}


using UnityEngine;

public enum LevelObjectiveType
{
	defeatObj,
	protectObj,
	reachLocation
}

[System.Serializable]
public class LevelObjective
{
	public GameObject target;
	public LevelObjectiveType type;

}



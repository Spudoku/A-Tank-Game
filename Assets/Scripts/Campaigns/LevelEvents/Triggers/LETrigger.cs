using Codice.Client.BaseCommands;
using UnityEngine;


[System.Serializable]
public class LETrigger
{
	[SerializeReference, SubclassSelector]
	[SerializeField] protected LevelEvent resultEvent;

	public void TriggerEvent()
	{
		resultEvent.RunEvent();
	}
}

[System.Serializable]
public class LEKillNPC : LETrigger
{
	public GameObject target;

	public bool CheckNPCDeath(GameObject go)
	{
		if (go == target)
		{
			TriggerEvent();
			return true;
		}
		return false;
	}
}

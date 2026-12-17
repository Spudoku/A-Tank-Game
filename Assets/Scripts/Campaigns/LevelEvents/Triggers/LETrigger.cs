using Codice.Client.BaseCommands;
using UnityEngine;


[System.Serializable]
public class LETrigger
{
	[SerializeReference, SubclassSelector]
	[SerializeField] protected LevelEvent[] resultEvents;

	public void TriggerEvent()
	{
		foreach (LevelEvent resultEvent in resultEvents)
		{
			resultEvent.RunEvent();
		}

	}

	public virtual void Subscribe()
	{

	}

	public virtual void Unsubscribe()
	{

	}
}

[System.Serializable]
public class LEKillNPC : LETrigger
{
	public GameObject target;
	public bool protectThisNPC = false;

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


[System.Serializable]
public class LEEnterLocation : LETrigger
{
	LocationTrigger locationTrigger;

	public override void Subscribe()
	{
		base.Subscribe();
		LocationTrigger.enterLocation += OnLocationTriggerEntered;
	}

	public override void Unsubscribe()
	{
		base.Unsubscribe();
		LocationTrigger.enterLocation -= OnLocationTriggerEntered;
	}

	public void OnLocationTriggerEntered(LocationTrigger trigger)
	{
		if (locationTrigger == null)
		{
			Debug.LogWarning("[LEEnterLocation] warning: locationTrigger is null!");
		}

		if (trigger != null && trigger == locationTrigger)
		{
			TriggerEvent();
		}
	}
}

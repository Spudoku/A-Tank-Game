using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelData : MonoBehaviour
{
	[Header("Cosmetic")]
	public string LevelName;
	public Sprite thumbnail;

	// objectives?






	[Header("Items")]
	public ItemStack[] startingItems;
	public bool keepItemsFromPrevious = false;      // if true, save items from inventory in previous level, otherwise clear inventory before
													// giving items
	#region Level Objectives
	[SerializeReference, SubclassSelector]
	public LETrigger[] objectives = new LETrigger[0];
	public float timeLimit = 300f;          // time given to complete objective
											// [Header("Type 0: Defeat Object")]
											// public DamageableObject objToDefeat;

	// [Header("Type 1: Survive For Time")]
	// // default is just survive for whatever value is in timeLimit

	// [Header("Type 2: Protect Object")]

	// public DamageableObject protectObj;

	// [Header("Type 3: getToLocation")]
	// public Transform locationMarker;
	// public float radius = 1f;                   // how close player needs to be from locationMarker


	#endregion

	[Header("Level Events")]
	[SerializeReference, SubclassSelector]
	public LETrigger[] levelEventTriggers;


	void OnEnable()
	{
		foreach (LETrigger objective in objectives)
		{
			objective.Subscribe();
		}
	}

	void OnDisable()
	{
		foreach (LETrigger objective in objectives)
		{
			objective.Unsubscribe();
		}
	}
	// just in case this component needs to be in charge of something;
	// called by CampaignManager when level is loaded
	public void InitLevelData()
	{
		// 
		Debug.Log("[LevelData.InitLevelData] Level Data loaded!");
	}
}

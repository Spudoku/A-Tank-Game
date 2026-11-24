using UnityEngine;
using UnityEngine.SceneManagement;

/*
	This data should be read from Campaign/Level-Manager, which will
	work with NPC manager and the player object to determine if level
	objectives are met
*/

[CreateAssetMenu(fileName = "Level", menuName = "Scriptable Objects/Campaigns/Level")]
public class Level : ScriptableObject
{
	[Header("Cosmetic")]
	public string LevelName;
	public Sprite thumbnail;

	[Header("The Scene")]
	public string sceneName;

	// objectives?
	public enum LevelObjective
	{
		defeatObject = 0,
		surviveForTime = 1,
		protectObject = 2,
		getToLocation = 3,
	}





	[Header("Items")]
	public ItemStack[] startingItems;
	public bool keepItemsFromPrevious = false;      // if true, save items from inventory in previous level, otherwise clear inventory before
													// giving items
	#region Level Objectives

	public LevelObjective[] objective = new LevelObjective[0];
	public float timeLimit = 300f;          // time given to complete objective
	[Header("Type 0: Defeat Object")]
	public DamageableObject objToDefeat;

	[Header("Type 1: Survive For Time")]


	[Header("Type 2: Protect Object")]

	public DamageableObject protectObj;

	[Header("Type 3: getToLocation")]
	public Transform locationMarker;
	public float radius = 1f;                   // how close player needs to be from locationMarker


	#endregion
	public void LoadLevel()
	{
		if (!string.IsNullOrEmpty(sceneName))
		{
			SceneManager.LoadScene(sceneName);
		}

	}

	public static bool VerifySceneName(string scene)
	{
		if (string.IsNullOrEmpty(scene))
		{
			return false;
		}



		return true;
	}
}

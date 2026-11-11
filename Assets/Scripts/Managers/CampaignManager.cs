using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CampaignManager : MonoBehaviour
{
	public static CampaignManager Instance;
	[SerializeField] Campaign currentCampaign;
	[SerializeField] int currentLevelIndex;

	[Header("Data from Current Level")]
	public float timer = 0f;


	[SerializeField] private LevelData currentLevel;

	// player related data
	private PlayerController player;
	private PlayerHealth playerHP;


	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Awake()
	{
		// 1. Check if an instance already exists
		if (Instance != null && Instance != this)
		{
			// Destroy the entire duplicate GameObject, not just the script component
			Destroy(gameObject);
			return;
		}

		// 2. Set this as the instance
		Instance = this;
		DontDestroyOnLoad(gameObject);
	}

	// Update is called once per frame
	void Update()
	{

	}

	public void LoadCampaignFromBeginning(Campaign campaign)
	{
		LoadCampaign(campaign, 0);
	}

	public void LoadCampaign(Campaign campaign, int index)
	{
		// validating input
		if (campaign == null)
		{
			Debug.LogError("[CampaignManager.LoadCampaign] error: campaign passed was null!");
			return;
		}

		if (index < 0 || index >= campaign.levelSceneNames.Length)
		{
			Debug.LogError($"[CampaignManager.LoadCampaign] error: index of campaign was null");
			return;
		}
		currentCampaign = campaign;
		currentLevelIndex = index;
		StartCoroutine(LoadLevel(currentCampaign, currentLevelIndex));
	}

	public IEnumerator LoadLevel(Campaign campaign, int index)
	{
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(campaign.levelSceneNames[index]);
		// may need code to check if scene is fully loaded

		while (!asyncLoad.isDone)
		{
			yield return null;
		}
		SetCurrentLevelData();
	}





	private void SetCurrentLevelData()
	{
		currentLevel = FindFirstObjectByType<LevelData>();
		player = FindFirstObjectByType<PlayerController>();
		playerHP = FindFirstObjectByType<PlayerHealth>();

		// initialize player
		player.SetInputEnabled(true);

		// initialize level
		currentLevel.InitLevelData(); // just in case
	}


	/*
		TODO:
		1. work with NPC manager, and Player stuff to detect win conditions
		2. figure out persistent data stuff
	*/

	public void CheckNPCDeathAgainstOBJ(DamageableObject npc)
	{

		for (int i = 0; i < currentLevel.objective.Length; i++)
		{
			LevelData.LevelObjective objective = currentLevel.objective[i];


			switch (objective)
			{
				case LevelData.LevelObjective.defeatObject:
					// indicate success

					if (npc == currentLevel.objToDefeat)
					{
						Debug.Log($"Level has been won (defeated {currentLevel.objToDefeat.gameObject.name})");
						OnCurrentLevelWon();
					}
					break;

				case LevelData.LevelObjective.protectObject:
					// indicate that a fail condition has ocurred
					break;

			}
		}

	}

	private void OnLevelEnd(bool isWin)
	{
		player.SetInputEnabled(false);
		playerHP.isInvincible = true;
		if (isWin)
		{
			OnCurrentLevelWon();
		}
		else
		{
			OnCurrentLevelFailed();
		}
	}

	private void OnPlayerDeath()
	{
		// indicate failure of currentLevel
		OnCurrentLevelFailed();
	}

	private void OnCurrentLevelWon()
	{
		// make player invincible
		HUDmanager.Instance.FindAndExecuteFailUI();
	}

	private void OnCurrentLevelFailed()
	{
		// make player invincible (if still alive)
	}

	private void StopGame()
	{

	}
}

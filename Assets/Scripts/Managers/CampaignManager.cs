using System.Collections;
using Codice.Client.Common.GameUI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CampaignManager : MonoBehaviour
{

	public static CampaignManager Instance;
	public string mainMenuSceneName = "";
	[SerializeField] Campaign currentCampaign;
	[SerializeField] int currentLevelIndex;

	[Header("Data from Current Level")]
	public float timer = 0f;


	[SerializeField] private LevelData currentLevel;

	// player related data
	private PlayerController player;
	private PlayerHealth playerHP;

	private WaitForSeconds oneSecond = new(1f);
	private WaitForEndOfFrame waitForEndOfFrame = new();

	private IEnumerator levelTimerCoroutine;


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
	void OnEnable()
	{
		LevelFailUI.QuitToMenu += BackToMainMenu;
		LevelFailUI.NextLevel += NextLevel;
		LevelFailUI.RestartLevel += RestartLevel;

		PlayerHealth.PlayerDied += OnPlayerDeath;
	}

	void OnDisable()
	{
		LevelFailUI.QuitToMenu -= BackToMainMenu;
		LevelFailUI.NextLevel -= NextLevel;
		LevelFailUI.RestartLevel -= RestartLevel;
		PlayerHealth.PlayerDied -= OnPlayerDeath;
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
		if (levelTimerCoroutine != null)
		{
			StopCoroutine(levelTimerCoroutine);
		}

		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(campaign.levelSceneNames[index]);
		// may need code to check if scene is fully loaded
		currentCampaign = campaign;

		currentLevelIndex = index;
		while (!asyncLoad.isDone)
		{
			yield return null;
		}
		currentLevel = FindFirstObjectByType<LevelData>();
		SetCurrentLevelData();
		levelTimerCoroutine = RunLevelTimer(currentLevel.timeLimit);
		StartCoroutine(levelTimerCoroutine);
	}





	private void SetCurrentLevelData()
	{

		player = FindFirstObjectByType<PlayerController>();
		playerHP = FindFirstObjectByType<PlayerHealth>();


		// initialize player
		player.SetInputEnabled(true);

		// initialize level
		currentLevel.InitLevelData(); // just in case
		Debug.Log("[CampaignManager.SetCurrentLevelData] trying to give player items from level data!");
		HUDmanager.Instance.GivePlayerItems(currentLevel.startingItems);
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

	public void BackToMainMenu()
	{
		if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
		{
			SceneManager.LoadScene(mainMenuSceneName);
			// HUDmanager.Instance.HideAllFailUI();
			currentCampaign = null;
			currentLevel = null;
			currentLevelIndex = -1;
		}

	}

	public void NextLevel()
	{
		// determine which the next level should be
		string nextLevel = currentCampaign.levelSceneNames[currentLevelIndex + 1];
		Debug.Log($"[CampaignManager.NextLevel] currentCampaign: {currentCampaign.CampaignName}; currentLevelIndex: {currentLevelIndex}");
		Debug.Log($"[CampaignManager.NextLevel] trying to load level called {nextLevel}");

		StartCoroutine(LoadLevel(currentCampaign, currentLevelIndex + 1));
	}

	public void RestartLevel()
	{
		StartCoroutine(LoadLevel(currentCampaign, currentLevelIndex));
	}

	private void OnLevelEnd(bool isWin)
	{
		StopAllCoroutines();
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
		OnLevelEnd(false);
	}

	private void OnCurrentLevelWon()
	{
		// make player invincible

		if (IsLastInCampaign(currentLevelIndex))
		{
			HUDmanager.Instance.ExecuteCampaignWinUI();
		}
		else
		{
			HUDmanager.Instance.ExecuteWinUI();
		}


		// check if level is last in campaign
	}

	private void OnCurrentLevelFailed()
	{
		StopAllCoroutines();
		// make player invincible (if still alive)
		HUDmanager.Instance.ExecuteFailUI();
	}

	private void StopGame()
	{
		StopAllCoroutines();
	}



	private bool IsLastInCampaign(int index)
	{
		return currentLevelIndex == currentCampaign.levelSceneNames.Length - 1;
	}

	#region Timer
	private void StartTimer()
	{

	}

	private IEnumerator RunLevelTimer(float startTime)
	{
		float curTime = startTime;
		HUDmanager.Instance.SetLevelTimer(curTime);
		while (curTime > 10f)
		{
			HUDmanager.Instance.SetLevelTimer(curTime);
			curTime--;
			// Debug.Log($"[CampaignManager.RunLevelTimer] current time is {curTime}");
			yield return oneSecond;
		}

		while (curTime > 0f)
		{
			HUDmanager.Instance.SetLevelTimer(curTime);
			curTime -= Time.deltaTime;
			// Debug.Log($"[CampaignManager.RunLevelTimer] current time is {curTime}");
			yield return waitForEndOfFrame;
		}

		// if timer runs out, level ends
		OnLevelEnd(false);
	}
	#endregion
}

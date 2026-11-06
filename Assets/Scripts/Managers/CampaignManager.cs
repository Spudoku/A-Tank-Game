using UnityEngine;

public class CampaignManager : MonoBehaviour
{
	public static CampaignManager Instance;
	[SerializeField] Campaign currentCampaign;
	[SerializeField] int currentLevelIndex;

	private Level currentLevel;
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

		if (index < 0 || index >= campaign.levels.Length)
		{
			Debug.LogError($"[CampaignManager.LoadCampaign] error: index of campaign was null");
			return;
		}
		currentCampaign = campaign;
		currentLevelIndex = index;
		currentCampaign.LoadLevel(currentLevelIndex);
	}

	/*
		TODO:
		1. work with NPC manager, and Player stuff to detect win conditions
		2. figure out persistent data stuff
	*/
}

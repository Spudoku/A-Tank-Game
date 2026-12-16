using UnityEngine;

public class MainMenu : MonoBehaviour
{
	[SerializeField] Campaign sampleCampaign;
	[SerializeField] Campaign DemoDroneDemoCampaign;
	[SerializeField] Campaign bunkertest;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{

	}

	public void OnTestButtonPressed()
	{
		CampaignManager.Instance.LoadCampaignFromBeginning(sampleCampaign);
	}

	public void OnDemoDroneDemoPRessed()
	{
		CampaignManager.Instance.LoadCampaignFromBeginning(DemoDroneDemoCampaign);
	}

	public void OnBunkerPressed()
	{
		CampaignManager.Instance.LoadCampaignFromBeginning(bunkertest);
	}
}

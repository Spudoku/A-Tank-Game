using UnityEngine;

public class MainMenu : MonoBehaviour
{
	[SerializeField] Campaign sampleCampaign;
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
}

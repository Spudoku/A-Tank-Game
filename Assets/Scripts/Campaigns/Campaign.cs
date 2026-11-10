using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Campaign", menuName = "Scriptable Objects/Campaigns/Campaign")]
public class Campaign : ScriptableObject
{

	[Header("Cosmetic")]
	public string CampaignName;
	public string description;
	public Sprite thumbnail;
	[Header("Data")]
	public string[] levelSceneNames;

	public void LoadLevel(int index)
	{
		// validate index
		if (index < 0 || index >= levelSceneNames.Length)
		{
			Debug.LogError($"[Campaign.LoadLevel] invalid index of {index}");
			return;
		}

		SceneManager.LoadScene(levelSceneNames[index]);
	}
}

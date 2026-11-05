using UnityEngine;

[CreateAssetMenu(fileName = "Campaign", menuName = "Scriptable Objects/Campaigns/Campaign")]
public class Campaign : ScriptableObject
{
	public Level[] levels;

	public void LoadLevel(int index)
	{
		// validate index
		if (index < 0 || index >= levels.Length)
		{
			Debug.LogError($"[Campaign.LoadLevel] invalid index of {index}");
			return;
		}

		levels[index].LoadLevel();
	}
}

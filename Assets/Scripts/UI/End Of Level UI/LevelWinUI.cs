using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class LevelWinUI : LevelFailUI
{



	public void OnNextLevelPressed()
	{
		// ask CampaignManager to move to next level
		StopAllCoroutines();
		StartCoroutine(NextLevelAfterButtonSound());
	}


}

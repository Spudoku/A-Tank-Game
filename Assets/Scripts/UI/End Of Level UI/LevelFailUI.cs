using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class LevelFailUI : MonoBehaviour
{

	[SerializeField] protected TMP_Text description;
	protected const string debugDescription = "I am very sad that you failed. PLASLEJIKHLKJSDHFLKJHASDFLKJHSF DLKJTGHSADLKJFHSLKDJHFKLJSDHFKJLSHDKFHKSJLDHFLKJSDH";

	protected const float DEFAULT_WRITE_TIME = 1f;
	protected const float TARGET_CHARACTER_RATE = 60;

	[SerializeField] protected Button[] buttons;

	public static event Action QuitToMenu;
	public static event Action NextLevel;
	public static event Action RestartLevel;

	protected void Awake()
	{

	}

	public void ShowUI(string description)
	{
		gameObject.SetActive(true);
		StartCoroutine(WriteDescriptionText(debugDescription));

	}

	protected IEnumerator WriteDescriptionText(string text)
	{
		description.text = string.Empty;

		int textLen = text.Length;
		float charInterval = CalcCharacterInterval(text);

		WaitForSeconds waitForSeconds = new(charInterval);

		for (int i = 0; i < textLen; i++)
		{
			description.text += text[i];
			yield return waitForSeconds;
		}

		yield return null;
	}



	public void OnRestartPressed()
	{
		StopAllCoroutines();
		StartCoroutine(RestartAfterButtonSound());
	}

	public void OnQuitToMenuPressed()
	{
		StopAllCoroutines();

		// quit to menu after sound effect plays

		StartCoroutine(QuitToMenuAfterButtonSound());
	}


	protected IEnumerator RestartAfterButtonSound()
	{
		// play sound

		// wait for length of sound

		yield return null;

		// broadcast action that tells CampaignManager to trigger level restart
		RestartLevel?.Invoke();

	}

	protected IEnumerator QuitToMenuAfterButtonSound()
	{
		// play sound

		// wait for length of sound
		yield return null;

		// broadcast action that tells CampaignManager to go to main menu
		QuitToMenu?.Invoke();

	}

	protected IEnumerator NextLevelAfterButtonSound()
	{
		// play sound

		// wait for length of sound
		yield return null;

		// broadcast action that tells CampaignManager to go to main menu
		NextLevel?.Invoke();

	}

	// return the bleh in your mom
	protected float CalcCharacterInterval(string text)
	{
		int textLen = text.Length;

		if ((float)textLen / TARGET_CHARACTER_RATE < DEFAULT_WRITE_TIME)
		{
			Debug.Log($"[LevelFailUI.CalcCharacterInterval] returning the value {(float)textLen / DEFAULT_WRITE_TIME} using default write time");
			return (float)DEFAULT_WRITE_TIME / textLen;
		}
		Debug.Log($"[LevelFailUI.CalcCharacterInterval] returning the value {(float)textLen / TARGET_CHARACTER_RATE} using target character rate");
		// 60 / x = 1.9

		// 1 / (len / 60)
		// len / 60;
		return 1f / TARGET_CHARACTER_RATE;

	}

	protected void DisableAllButtons()
	{
		foreach (Button button in buttons)
		{
			button.enabled = false;
		}
	}
}

using System.Collections;
using Codice.Client.BaseCommands;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class LevelFailUI : MonoBehaviour
{
	[SerializeField] protected TMP_Text description;
	protected const string debugDescription = "I am very sad that you failed.";

	protected const float DEFAULT_WRITE_TIME = 1f;
	protected const float TARGET_CHARACTER_RATE = 60;

	[SerializeField] protected Button[] buttons;



	protected void Awake()
	{
		// gameObject.SetActive(false);
	}

	public void ShowUI(string description)
	{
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


	}

	protected IEnumerator QuitToMenuAfterButtonSound()
	{
		// play sound

		// wait for length of sound
		yield return null;

		// broadcast action that tells CampaignManager to go to main menu


	}

	// return the bleh in your mom
	protected float CalcCharacterInterval(string text)
	{
		int textLen = text.Length;

		if ((float)textLen / DEFAULT_WRITE_TIME > TARGET_CHARACTER_RATE)
		{
			return (float)textLen / DEFAULT_WRITE_TIME;
		}

		return (float)textLen / TARGET_CHARACTER_RATE;

	}

	protected void DisableAllButtons()
	{
		foreach (Button button in buttons)
		{
			button.enabled = false;
		}
	}
}

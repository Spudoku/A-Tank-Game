using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : DamageableObject
{
	public static event Action PlayerDied;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	protected override IEnumerator Die()
	{


		Component[] components = GetComponents<Component>();
		foreach (Component component in components)
		{
			if (component is MonoBehaviour mono && component != this)
			{
				mono.enabled = false;
			}
		}

		yield return null;

		// now can play death effects safely
		PlayerDied?.Invoke();
		gameObject.SetActive(false);
		// SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}


}

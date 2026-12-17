using System;
using UnityEngine;

public class LocationTrigger : MonoBehaviour
{
	public Collider2D collider;
	static string playerTag = "Player";
	public float timeSpentHere = 0f;

	public static event Action<LocationTrigger> enterLocation;
	public static event Action<LocationTrigger> exitLocation;

	public bool playerInLocation;




	void OnTriggerEnter2D(Collider2D collision)
	{
		GameObject go = collision.gameObject;
		if (CheckForPlayerTag(go))
		{
			enterLocation?.Invoke(this);
			playerInLocation = true;
		}
	}

	void OnTriggerExit2D(Collider2D collision)
	{
		GameObject go = collision.gameObject;
		if (CheckForPlayerTag(go))
		{
			exitLocation?.Invoke(this);
			playerInLocation = false;
		}
	}

	bool CheckForPlayerTag(GameObject obj)
	{
		return obj.CompareTag(playerTag);
	}
}

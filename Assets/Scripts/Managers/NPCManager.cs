using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// manager that tracks all DamageableObjects
public class NPCManager : MonoBehaviour
{
	public static NPCManager Instance;

	public List<GameObject> TrackedObjects = new();

	void OnEnable()
	{
		// log actions
		DamageableObject.OnTrackGO += TrackGameObject;
		DamageableObject.OnUntrackGO += UnTrackGameObject;

		ItemGameObject.OnTrackGO += TrackGameObject;
		ItemGameObject.OnUntrackGO += UnTrackGameObject;

		WeaponInstruction.OnTrackGO += TrackGameObject;
		WeaponInstruction.OnUntrackGO += UnTrackGameObject;
	}

	void OnDisable()
	{
		// un-trach actions
		DamageableObject.OnTrackGO -= TrackGameObject;
		DamageableObject.OnUntrackGO -= UnTrackGameObject;

		ItemGameObject.OnTrackGO -= TrackGameObject;
		ItemGameObject.OnUntrackGO -= UnTrackGameObject;

		WeaponInstruction.OnTrackGO -= TrackGameObject;
		WeaponInstruction.OnUntrackGO -= UnTrackGameObject;
	}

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
		StartCoroutine(FindAndTrackObjs());
	}


	// track all DamageableObjects
	private IEnumerator FindAndTrackObjs()
	{
		yield return null;

		DamageableObject[] damageableObjects = FindObjectsByType<DamageableObject>(FindObjectsSortMode.None);
		Debug.Log($"[NPCManager] Found {damageableObjects.Length} unique DamageableObjects!");
		foreach (DamageableObject damageableObject in damageableObjects)
		{
			Debug.Log($"[NPCManager] tracking {damageableObject.gameObject.name} in FindAndTrackObjs");
			TrackGameObject(damageableObject.gameObject);
		}
	}

	// Note: must be called for each NPC that needs to be tracked
	// by this. This includes anything with a health bar.
	public void TrackGameObject(GameObject obj)
	{
		Debug.Log($"[NPCManager] tracking {obj.name} in TrackGameObject method!");
		if (obj.TryGetComponent<DamageableObject>(out var damageableObject))
		{
			HealthBarManager.Instance.AddNewHealthBar(damageableObject);
		}
		TrackedObjects.Add(obj);
	}

	public void UnTrackGameObject(GameObject obj)
	{
		TrackedObjects.Remove(obj);
		if (obj.TryGetComponent<DamageableObject>(out var damageableObject))
		{
			HealthBarManager.Instance.DisableHealthBar(damageableObject);
			CampaignManager.Instance.CheckNPCDeathAgainstOBJ(damageableObject);
		}

	}

	/*
	TODO:
	1. broadcast message when object is killed (so CampaignManager can pick up on it)
	
	*/
}

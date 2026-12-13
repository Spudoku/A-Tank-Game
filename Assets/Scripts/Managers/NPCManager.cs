using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// manager that tracks all DamageableObjects
public class NPCManager : MonoBehaviour
{
	public static NPCManager Instance;

	public List<GameObject> TrackedObjects = new();
	[SerializeField] private HashSet<GameObject> trackedHashSet = new();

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
		DamageableObject[] damageableObjects = FindObjectsByType<DamageableObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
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
		if (obj == null || !trackedHashSet.Add(obj))
		{
			return;
		}

		// Debug.Log($"[NPCManager.TrackGameObject] tracking {obj.name} in TrackGameObject method!");


		if (obj.TryGetComponent<DamageableObject>(out var damageableObject))
		{
			Debug.Log($"[NPCManager.TrackGameObject] Adding Healthbar for {damageableObject.gameObject.name}");
			HealthBarManager.Instance.AddNewHealthBar(damageableObject);
		}
		TrackedObjects.Add(obj);
	}

	public void UnTrackGameObject(GameObject obj)
	{
		if (obj == null || !trackedHashSet.Remove(obj))
		{
			return;
		}

		TrackedObjects.Remove(obj);
		Debug.Log($"[NPCManager] un-tracking {obj.name} in UnTrackGameObject method!");
		if (obj.TryGetComponent<DamageableObject>(out var damageableObject))
		{
			HealthBarManager.Instance.DisableHealthBar(damageableObject);
			CampaignManager.Instance.CheckNPCDeathAgainstOBJ(damageableObject);
		}
		// obj.SetActive(false);
	}

	/*
	TODO:
	1. broadcast message when object is killed (so CampaignManager can pick up on it)
	
	*/

	public bool IsTrackingObject(GameObject obj)
	{
		return TrackedObjects.Contains(obj);
	}
}

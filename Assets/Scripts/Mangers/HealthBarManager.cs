using System.Collections.Generic;
using UnityEngine;

public class HealthBarManager : MonoBehaviour
{
	[SerializeField] Transform UIParent;
	public static HealthBarManager Instance;

	Dictionary<DamageableObject, GameObject> healthBars = new();

	[SerializeField] GameObject HealthbarPrefab;

	public bool isReady = false;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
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
		Debug.Log("HealthbarManager instance is not null!");

		if (!HealthbarPrefab.GetComponent<HealthBar>())
		{
			Debug.Log("[HealthbarManager] Healthbar Prefab has no Healthbar component!");
		}

		isReady = true;
	}

	public void AddNewHealthBar(DamageableObject target)
	{
		// instantiate new prefab instance
		GameObject newHealthbar = Instantiate(HealthbarPrefab, UIParent);
		if (newHealthbar.TryGetComponent<HealthBar>(out var healthBar))
		{
			healthBar.Initialize(target);
			healthBars[target] = newHealthbar;
		}
	}

	public void DisableHealthBar(DamageableObject target)
	{

		if (healthBars.ContainsKey(target))
		{
			healthBars[target].SetActive(false);
		}

	}

	public void EnableHealthBar(DamageableObject target)
	{
		if (healthBars.ContainsKey(target))
		{
			healthBars[target].SetActive(true);
		}

	}
}

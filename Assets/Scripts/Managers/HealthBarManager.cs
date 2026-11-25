using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class HealthBarManager : MonoBehaviour
{
	[SerializeField] Transform UIParent;
	public static HealthBarManager Instance;

	Dictionary<DamageableObject, GameObject> healthBars = new();

	[SerializeField] GameObject HealthbarPrefab;

	public bool isReady = false;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void OnEnable()
	{
		DamageableObject.OnStatsChanged += UpdateHealthBar;
	}
	void OnDisable()
	{
		DamageableObject.OnStatsChanged -= UpdateHealthBar;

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
		if (healthBars.ContainsKey(target))
		{
			Debug.Log($"[HealthbarManager.AddNewHealthBar] target {target.gameObject.name} already has a healthbar!");
			return;
		}

		Debug.Log($"[HealthbarManager.AddNewHealthBar] adding a healthbar for target {target.gameObject.name}");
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

	private void UpdateHealthBar(DamageableObject target)
	{

		if (healthBars.ContainsKey(target))
		{
			Debug.Log($"[HealthbarManager.UpdateHealthBar] Updating health bar of target {target.gameObject.name}");
			if (healthBars[target].TryGetComponent<HealthBar>(out var healthBar))
			{
				healthBar.UpdateMaxHP(target.BaseStats.BaseHP);
			}

		}
		else
		{
			Debug.Log($"[HealthbarManager.UpdateHealthBar] creating new health bar for target {target.gameObject.name}");
			AddNewHealthBar(target);
		}
	}
}

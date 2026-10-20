using System;
using System.Collections;
using UnityEngine;

public class DamageableObject : MonoBehaviour
{
	public enum Team
	{
		player,
		enemy,
		empty
	}

	public Team team = Team.empty;
	public float MaxHealth = 1;
	public float CurHealth;

	public Action<float> OnHealthChanged;
	public Action<float> OnMaxHealthChanged;

	void OnEnable()
	{
		if (MaxHealth < 1)
		{
			MaxHealth = 1;
		}
		CurHealth = MaxHealth;



	}


	void Start()
	{

	}

	void OnDisable()
	{



	}


	public void Damage(float amount)
	{
		ChangeHp(-Mathf.Abs(amount));
	}

	public void Heal(float amount)
	{
		ChangeHp(Mathf.Abs(amount));
	}

	protected void ChangeHp(float amount)
	{
		CurHealth += amount;
		// Debug.Log($"[DamageableObject.ChangeHP] {gameObject} now has {CurHealth} HP!");
		if (CurHealth > MaxHealth)
		{
			CurHealth = MaxHealth;
		}
		else if (CurHealth <= 0f)
		{
			StartCoroutine(Die());
		}

		OnHealthChanged?.Invoke(CurHealth);
	}

	protected void ChangeMaxHp(float amount)
	{
		MaxHealth += amount;

		if (MaxHealth <= 1.0f)
		{
			MaxHealth = 1.0f;
		}

		OnMaxHealthChanged?.Invoke(MaxHealth);
	}

	protected virtual IEnumerator Die()
	{
		yield return null;

		Component[] components = GetComponents<Component>();
		foreach (Component component in components)
		{
			if (component is MonoBehaviour mono && component != this)
			{
				mono.enabled = false;
			}
		}

		// now can play death effects safely

		Despawn();
	}

	// no fancy effects
	public void Despawn()
	{
		NPCManager.Instance.UnTrackGameObject(gameObject);
		Destroy(gameObject);
	}

	private IEnumerator WaitForManagers()
	{
		while (NPCManager.Instance == null && HealthBarManager.Instance == null)
		{
			yield return null;
		}

		NPCManager.Instance.TrackGameObject(gameObject);
		HealthBarManager.Instance.EnableHealthBar(this);
	}
}

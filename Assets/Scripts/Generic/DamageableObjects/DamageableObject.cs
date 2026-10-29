using System;
using System.Collections;
using UnityEngine;

// TODO: add capability for more teams?
public enum Team
{
	player,
	enemy,
	empty
}

public class DamageableObject : MonoBehaviour
{
	protected static float healthRegenTime = 0.2f;
	protected static WaitForSeconds healthRegenWaiter = new(healthRegenTime);

	[Header("Base Stats")]
	public BaseStats BaseStats;

	public Team Team;
	public float MaxHealth;
	public float CurHealth;
	public float HPRegen;
	public Action<float> OnHealthChanged;
	public Action<float> OnMaxHealthChanged;
	public static event Action<GameObject> OnTrackGO;
	public static event Action<GameObject> OnUntrackGO;

	void OnEnable()
	{
		if (BaseStats)
		{
			InitBaseStats();
		}
		else
		{
			InitDefaultBaseStats();
		}


		if (MaxHealth < 1)
		{
			MaxHealth = 1;
		}
		CurHealth = MaxHealth;

		StartCoroutine(HPRegenClock());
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

		OnUntrackGO?.Invoke(gameObject);
		StopAllCoroutines();
		Destroy(gameObject);
	}

	protected IEnumerator HPRegenClock()
	{
		while (true)
		{
			yield return healthRegenWaiter;
			if (HPRegen > 0)
			{
				Heal(HPRegen / (1f / healthRegenTime));
			}

		}
	}

	protected void InitBaseStats()
	{
		MaxHealth = Mathf.Max(BaseStats.BaseHP, 1f);
		HPRegen = Mathf.Max(BaseStats.BaseHPRegen, 0f);

		Team = BaseStats.team;


	}

	protected void InitDefaultBaseStats()
	{
		MaxHealth = Mathf.Max(BaseStats.DEFAULT_HP, 1f);
		HPRegen = Mathf.Max(BaseStats.DEFAULT_HP_REGEN, 0f);
		Team = Team.empty;
	}
}

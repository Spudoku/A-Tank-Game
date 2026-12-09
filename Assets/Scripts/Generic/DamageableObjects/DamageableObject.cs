using System;
using System.Collections;
using UnityEditor;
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

	public static event Action<DamageableObject> OnStatsChanged;

	public bool isInvincible = false;

	private bool _isQuitting;

	private void OnApplicationQuit()
	{
		_isQuitting = true;
	}



	void OnEnable()
	{
		if (BaseStats)
		{
			InitBaseStats();
		}
		else
		{
			// InitDefaultBaseStats();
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
		if (isInvincible)
		{
			return;
		}
		ChangeHp(-Mathf.Abs(amount));
	}

	public void Heal(float amount)
	{
		ChangeHp(Mathf.Abs(amount));
	}

	protected void ChangeHp(float amount)
	{
		if (isInvincible && amount < 0)
		{
			return;
		}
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
		Debug.Log("[DamageableObject.ChangeMaxHP] Invoking event OnHealthChanged");
		OnHealthChanged?.Invoke(CurHealth);
	}

	protected void ChangeMaxHp(float amount)
	{
		MaxHealth += amount;

		if (MaxHealth <= 1.0f)
		{
			MaxHealth = 1.0f;
		}
		Debug.Log("[DamageableObject.ChangeMaxHP] Invoking event OnMaxHealthChanged");
		OnMaxHealthChanged?.Invoke(MaxHealth);
	}

	protected virtual IEnumerator Die()
	{
		// TODO: death animation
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
		// this will call OnDestroy

		// 

		OnUntrackGO?.Invoke(gameObject);
		StopAllCoroutines();

		Destroy(gameObject);
	}

	// just in case something else destroys this
	void OnDestroy()
	{
		if (_isQuitting || !gameObject.scene.isLoaded)
		{
			return;
		}
		// OnUntrackGO?.Invoke(gameObject);
		StopAllCoroutines();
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
		CurHealth = MaxHealth;
		Team = BaseStats.team;

		OnStatsChanged?.Invoke(this);
		Debug.Log("[DamageableObject.ChangeMaxHP] Invoking event OnStatsChanged");
	}

	public void InitBaseStats(BaseStats stats)
	{
		MaxHealth = Mathf.Max(stats.BaseHP, 1f);
		HPRegen = Mathf.Max(stats.BaseHPRegen, 0f);
		Team = stats.team;
		CurHealth = MaxHealth;
		OnStatsChanged?.Invoke(this);
		Debug.Log("[DamageableObject.ChangeMaxHP] Invoking event OnStatsChanged");
	}

	protected void InitDefaultBaseStats()
	{
		MaxHealth = Mathf.Max(BaseStats.DEFAULT_HP, 1f);
		HPRegen = Mathf.Max(BaseStats.DEFAULT_HP_REGEN, 0f);
		CurHealth = MaxHealth;
		Team = Team.empty;
		OnStatsChanged?.Invoke(this);
		Debug.Log("[DamageableObject.ChangeMaxHP] Invoking event OnStatsChanged");
	}

	public static void DealConditionalDamage(GameObject owner, GameObject target, DamageableObject damageableObject, float damage, bool canDamageOwner, float selfDamageMult, bool heals)
	{

		bool dealDamage = false;
		float damageToDeal = damage;


		if (damageableObject != null)
		{
			if (owner != null)
			{
				Debug.Log($"[DamageableObject.DealConditionalDamage] damaging {target.name} with {damage} damage, candamageOwner = {canDamageOwner}, selfDamageMult = {selfDamageMult}, owner is {owner.name}");
				// deal damage if the target is the owner and can damage itself
				if (target == owner && canDamageOwner && target == owner)
				{
					dealDamage = true;
					damageToDeal *= selfDamageMult;
					Debug.Log($"[DamageableObject.DealConditionalDamage] multiplying damageToDeal by {selfDamageMult}, so now it should deal {damageToDeal} damage");

				}
				// deal damage if the target is the owner and can damage itself
				if (target != owner)
				{
					dealDamage = true;
				}
			}
			else
			{
				// always deal damage if no owner
				dealDamage = true;
			}


			if (dealDamage)
			{
				if (heals)
				{
					damageableObject.Heal(damageToDeal);
				}
				else
				{

					damageableObject.Damage(damageToDeal);
				}
			}


		}
	}
}

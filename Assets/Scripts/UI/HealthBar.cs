using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class HealthBar : MonoBehaviour
{

	public const string HITBOX_TAG = "mainHitbox";

	public const float VERTICAL_OFFSET_CONST = 1f;
	[SerializeField] Transform trackedObject;
	private float maxHP;                // maximum amount of hp to represent
	private float curHP;

	[SerializeField] GameObject healthBarBlockPrefab;

	public Vector2 offset;

	RectTransform rectTransform;


	[SerializeField] private List<HealthbarBlock> healthbarBlocks = new();

	[SerializeField] private DamageableObject trackedHp;


	void OnEnable()
	{





	}

	void OnDisable()
	{
		ClearTrackedHP();
	}

	private void ClearTrackedHP()
	{
		// stop tracking actions
		if (trackedHp == null)
		{
			return;
		}

		trackedHp.OnHealthChanged -= UpdateCurHP;
		trackedHp.OnMaxHealthChanged -= UpdateMaxHP;

	}

	public void Initialize(DamageableObject target)
	{
		trackedHp = target;
		////Debug,Log($"Initializing Healthbar! Target is {target.gameObject.name}");
		trackedObject = target.transform;
		ClearTrackedHP();

		if (!trackedHp)
		{
			return;
		}

		UpdateMaxHP(trackedHp.MaxHealth);
		UpdateCurHP(trackedHp.CurHealth);
		trackedHp.OnHealthChanged += UpdateCurHP;
		trackedHp.OnMaxHealthChanged += UpdateMaxHP;



		UpdateMaxHP(trackedHp.MaxHealth);
		UpdateCurHP(trackedHp.CurHealth);

		// track actions
		trackedHp.OnHealthChanged += UpdateCurHP;
		trackedHp.OnMaxHealthChanged += UpdateMaxHP;
	}

	void Start()
	{

		rectTransform = GetComponent<RectTransform>();


		offset = CalcOffset();


	}

	// Update is called once per frame
	void Update()
	{
		if (trackedObject)
		{
			Vector2 targetScreenPosition = Camera.main.WorldToScreenPoint((Vector2)trackedObject.position + offset);
			transform.position = targetScreenPosition;
		}



	}

	#region Rendering
	public void UpdateMaxHP(float value)
	{


		UpdateHealthBarBlocks(value);
		maxHP = value;
	}

	public void UpdateCurHP(float value)
	{
		// 
		curHP = value;
		SetBlockValues();
	}

	private void SetBlockValues()
	{
		int full = Math.Max(Mathf.FloorToInt(curHP / HealthbarBlock.HP_PER_BLOCK), 0);
		float remainder = curHP - (full * HealthbarBlock.HP_PER_BLOCK);

		//Debug.Log($"[Healthbar.SetBlockValues] {full} full blocks, remainder of {remainder}");

		for (int i = 0; i < full; i++)
		{
			//Debug.Log($"[Healthbar.SetBlockValues] currently initializing index {i} out of {full}");
			healthbarBlocks[i].SetNewHP(HealthbarBlock.HP_PER_BLOCK);
		}

		if (full == healthbarBlocks.Count)
		{
			return;
		}

		healthbarBlocks[full].SetNewHP(remainder);

		for (int i = full + 1; i < healthbarBlocks.Count; i++)
		{
			healthbarBlocks[i].SetNewHP(0);
		}
	}


	private void UpdateHealthBarBlocks(float value)
	{
		// determine count
		int count_needed = (int)Math.Ceiling(value / HealthbarBlock.HP_PER_BLOCK);
		int count_has = healthbarBlocks.Count;

		Debug.Log($"[Healthbar.CreateHealthBarBlocks] need {count_needed} blocks! Currently have {count_has} blocks!");

		if (count_has < count_needed)
		{
			// create new blocks
			Debug.Log($"[Healthbar.CreateHealthBarBlocks] creating {count_needed - count_has} new blocks");

			for (int i = 0; i < count_needed - count_has; i++)
			{
				GameObject newBlock = Instantiate(healthBarBlockPrefab, transform);
				healthbarBlocks.Add(newBlock.GetComponent<HealthbarBlock>());
			}


		}
		else if (count_has > count_needed)
		{
			// delete or create new?
			Debug.Log($"[Healthbar.CreateHealthBarBlocks] have a surplus of {count_has - count_needed} HealthBarBlocks");
			// disable the extras
			for (int i = count_needed - 1; i < count_has - 1; i++)
			{
				healthbarBlocks[i].gameObject.SetActive(false);
			}

			count_has -= count_needed;
		}
		else
		{
			Debug.Log("[Healthbar.CreateHealthBarBlocks] already have enough HealthBarBlocks");
			return;
		}


	}
	#endregion

	#region Offset
	private Vector2 CalcOffset()
	{
		Vector2 offset = Vector2.zero;
		if (trackedObject == null)
			return offset;

		float test = CalcOffsetFromHitbox(trackedObject.gameObject);

		offset.y += test + VERTICAL_OFFSET_CONST;

		return offset;
	}

	private float CalcOffsetFromHitbox(GameObject obj)
	{
		float offset = FindColliderHeight(FindChildWithTag(obj, HITBOX_TAG));

		return offset;
	}

	private float FindColliderHeight(GameObject obj)
	{
		if (obj == null)
			return 0.0f;

		if (obj.TryGetComponent<Collider2D>(out var collider))
		{
			return collider.bounds.size.y / 2;
		}
		return 0.0f;
	}

	// Deep search of children (depth first)
	private GameObject FindChildWithTag(GameObject root, string tag)
	{
		Transform[] childTransforms = root.GetComponentsInChildren<Transform>();

		foreach (Transform child in childTransforms)
		{
			GameObject cur = child.gameObject;
			if (cur.CompareTag(tag))
			{
				////Debug,Log($"[FindChildWithTag] child of {root.name} found with tag '{tag}: {cur.name}'");
				return cur;
			}
		}

		// no children with tag found
		////Debug,Log($"[FindChildWithTag] no child of {root.name} found with tag '{tag}'");
		return root;
	}

	#endregion


}

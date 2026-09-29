using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
	private float maxHP;                // maximum amount of hp to represent
	private float curHP;


	private List<HealthbarBlock> healthbarBlocks = new();
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{

	}

	public void UpdateMaxHP(float value)
	{
		maxHP = value;
	}

	public void UpdateCurHP(float value)
	{

	}

	private void UpdateHealthBar()
	{
		// take maxHP and create/remove HealthbarBlocks as needed
	}


}

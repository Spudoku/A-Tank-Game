using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HealthbarBlock : MonoBehaviour
{
	public static float HP_PER_BLOCK = 100f;
	[SerializeField] SpriteCollection barFrames;

	int frame_count;

	float hpAmount;

	private Image spriteRenderer;
	// linkedList basically...?
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Awake()
	{
		spriteRenderer = GetComponent<Image>();

		frame_count = barFrames.sprites.Length;
	}

	public void SetNewHP(float amount)
	{
		// Debug.Log($"[HealthbarBlock.SetSprite] setting new hp to {amount}");
		if (amount == hpAmount)
		{
			return;
		}

		// calc new sprite index
		// remember: 0 is 'empty'
		int newSprite = 0;
		if (amount > 0.0f && frame_count > 0)
		{
			newSprite = Math.Clamp(Mathf.CeilToInt((frame_count / HP_PER_BLOCK) * amount) - 1, 0, frame_count - 1);

		}





		hpAmount = amount;

		// Debug.Log($"[HealthbarBlock.SetSprite] sprite index: {newSprite}");

		spriteRenderer.sprite = barFrames.sprites[newSprite];
	}

}

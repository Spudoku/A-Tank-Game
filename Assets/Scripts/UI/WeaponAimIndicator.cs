using UnityEngine;

public class WeaponAimIndicator : MonoBehaviour
{
	const float BASE_SCALE_X = 0.75f;
	const float BASE_SCALE_Y = 0.25f;

	const float SIZE_PER_POWER = 0.05f;

	Vector2 scale;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		transform.localScale = new(BASE_SCALE_X, BASE_SCALE_Y);
		scale = Vector2.zero;
	}

	void Update()
	{
		transform.localScale = scale;
	}



	// to be called by PlayerController
	public void SetPosition(Vector2 pos, Quaternion rotation)
	{
		transform.SetPositionAndRotation(pos, rotation);
	}

	public void CalcLen(float mult)
	{
		scale.x = BASE_SCALE_X * mult;
	}

	public void CalcHeight(float angle)
	{
		// need current length
		float len = transform.localScale.x;
		float theta = Mathf.Deg2Rad * ((angle + 1f));
		float height = 2 * len * Mathf.Tan(theta);

		scale.y = height;
	}
}

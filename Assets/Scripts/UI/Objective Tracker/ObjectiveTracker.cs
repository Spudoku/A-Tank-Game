using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
	public const float VERTICAL_OFFSET = 1.75f;
	public const float MAX_SCALE = 1.5f;

	public const float MIN_SCALE = 0.25f;

	public float maxDistance = 2000f;

	[SerializeField] GameObject target;
	public enum ObjectiveTrackerType
	{
		objToKill,              // 
		objToProtect,           //
		placeToGo               // "control point" type shi
	}

	private ObjectiveTrackerType type;

	[SerializeField] private Vector2 offset;

	[SerializeField] Vector2 OffscreenOffset = new(16, 16);       // in pixels

	public bool targetIsOnScreen = false;

	void Awake()
	{

	}

	// Update is called once per frame
	void Update()
	{
		if (target == null)
		{
			Destroy(gameObject);
		}
		// TODO: update screen position based on world position of target
		SetPositionAndScale();


	}

	private void SetPositionAndScale()
	{
		// first check if object is on screen
		if (target == null)
		{
			return;

		}
		Vector3 screenpos = Camera.main.WorldToScreenPoint(target.transform.position);
		targetIsOnScreen = IsInScreen(screenpos);
		// Debug.Log($"[ObjectiveTracker.SetPositionAndScale] screenPos: {screenpos}");

		if (targetIsOnScreen)
		{
			transform.position = target.transform.position + (Vector3)offset;
			transform.localScale = Vector2.one * MAX_SCALE;
		}
		else
		{
			// project a line to the border of the screen and move the marker to it
			Vector2 screenCenter = new(Screen.width / 2, Screen.height / 2);
			Vector2 fromCenter = (Vector2)screenpos - screenCenter;

			Vector2 dir = fromCenter.normalized;

			// transform.position = (Vector2)Camera.main.ScreenToWorldPoint(screenCenter) + finalPos;
			float halfWidth = Mathf.Max(0f, screenCenter.x - OffscreenOffset.x);
			float halfHeight = Mathf.Max(0f, screenCenter.y - OffscreenOffset.y);

			float tX = Mathf.Approximately(dir.x, 0f) ? float.PositiveInfinity : halfWidth / Mathf.Abs(dir.x);
			float tY = Mathf.Approximately(dir.y, 0f) ? float.PositiveInfinity : halfHeight / Mathf.Abs(dir.y);

			float t = Mathf.Min(tX, tY);
			Vector2 clampedScreenPos = screenCenter + dir * t;


			Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(clampedScreenPos.x, clampedScreenPos.y, Camera.main.nearClipPlane + 10f));
			worldPos.z = transform.position.z; // Preserve 2D / tracker Z depth
			worldPos.y += VERTICAL_OFFSET;
			transform.position = worldPos;

			transform.localScale = Vector2.one * Mathf.Clamp(maxDistance / fromCenter.magnitude, MIN_SCALE, MAX_SCALE);
		}
	}



	private bool IsInScreen(Vector3 screenPos)
	{
		bool isWithinWidth = screenPos.x >= 0 && screenPos.x <= Screen.width;
		bool isWithinHeight = screenPos.y >= 0 && screenPos.y <= Screen.height;

		return isWithinHeight && isWithinWidth;
	}

	public void InitializeObjectiveTracker(ObjectiveTrackerType type, GameObject target)
	{
		this.type = type;
		this.target = target;

		offset = CalcVerticalOffset();
	}

	private Vector2 CalcVerticalOffset()
	{
		if (!target)
		{
			return Vector2.zero;
		}

		if (target.TryGetComponent<Collider2D>(out var collider))
		{
			return new(0, (collider.bounds.size.y / 2) + VERTICAL_OFFSET);
		}

		return Vector2.zero;
	}
}

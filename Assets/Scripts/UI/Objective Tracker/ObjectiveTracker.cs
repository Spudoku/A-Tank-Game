using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
	public const float VERTICAL_OFFSET = 1.75f;
	[SerializeField] GameObject target;
	public enum ObjectiveTrackerType
	{
		objToKill,              // 
		objToProtect,           //
		placeToGo               // "control point" type shi
	}

	private ObjectiveTrackerType type;

	[SerializeField] private Vector2 offset;

	private static Vector2 OffscreenOffset = new(16, 16);       // in pixels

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
		SetPosition();
	}

	private void SetPosition()
	{
		// first check if object is on screen
		if (target == null)
		{
			return;

		}
		Vector3 screenpos = Camera.main.WorldToScreenPoint(target.transform.position);
		targetIsOnScreen = IsInScreen(screenpos);
		Debug.Log($"[ObjectiveTracker.SetPosition] screenPos: {screenpos}");

		if (targetIsOnScreen)
		{
			transform.position = target.transform.position + (Vector3)offset;
		}
		else
		{
			// TODO: properly compute location if object is NOT on screen
			transform.position = new(Mathf.Clamp(target.transform.position.x, OffscreenOffset.x, Screen.width - OffscreenOffset.x),
			Mathf.Clamp(target.transform.position.y, OffscreenOffset.y, Screen.height - OffscreenOffset.y), 0);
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
			return new(collider.bounds.center.x, (collider.bounds.size.y / 2) + VERTICAL_OFFSET);
		}

		return Vector2.zero;
	}
}

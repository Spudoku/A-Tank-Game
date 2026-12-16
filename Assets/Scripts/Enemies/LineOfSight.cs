using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineOfSight : MonoBehaviour
{

	[SerializeField] List<GameObject> parentsAndCompanions = new();
	public static LayerMask LOSColliderBubbles;
	public float fovCone;
	public float sightRange;



	public LayerMask layerMask;
	public bool enableLaser = true;

	private LineRenderer lineRenderer;

	// pre-allocating raycast hits



	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		layerMask = LayerMask.GetMask(new string[] { "Ground", "LineOfSightBubbles" });
		lineRenderer = GetComponent<LineRenderer>();
		lineRenderer.positionCount = 2;

		LOSColliderBubbles = LayerMask.GetMask("LineOfSightBubbles");

		Physics2D.queriesStartInColliders = false;
	}

	// Update is called once per frame
	void Update()
	{
		if (enableLaser)
		{
			RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, sightRange, layerMask);
			Vector3 sightPoint;
			if (hit.collider != null)
			{
				sightPoint = hit.point;
			}
			else
			{
				sightPoint = transform.position + transform.right * sightRange;
			}

			lineRenderer.SetPosition(0, transform.position);
			lineRenderer.SetPosition(1, sightPoint);
		}

	}

	public bool CanSeeGO(GameObject go, float range)
	{
		// RaycastHit2D hit = Physics2D.Raycast(transform.position, go.transform.position - transform.position, range, layerMask);
		// Debug.DrawLine(transform.position, hit.point, Color.red, 5f);
		Debug.Log($"[LineOfSight.CanSeeGO] trying to look at {go.name} at range {range};");
		// // (hit.collider != null && (hit.collider.transform.parent.gameObject.Equals(go) || hit.collider.gameObject.GetComponentInParent<DamageableObject>()))
		// if (hit.collider != null && hit.collider.transform.parent.gameObject.Equals(go))
		// {
		// 	Debug.Log("[LineOfSight.CanSeeGO] found an object!");
		// 	return true;
		// }
		Vector2 dir = go.transform.position - transform.position;
		RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, dir.normalized, range, layerMask);
		Debug.DrawLine(transform.position, go.transform.position, Color.red, 5f);
		GameObject parentGO = transform.parent != null ? transform.parent.gameObject : null;
		foreach (RaycastHit2D hit in hits)
		{
			Debug.DrawLine(transform.position, go.transform.position, Color.green, 5f);
			if (hit.collider == null)
			{
				continue;
			}

			GameObject hitGo = hit.collider.gameObject;

			if (parentsAndCompanions.Contains(hitGo))
			{
				continue;
			}



			// check for LOSCollider object
			if (hitGo.TryGetComponent<LineOfSightCollider>(out var LOSCollider))
			{
				if (LOSCollider.parentObj == go)
				{
					return true;
				}
				else if (parentsAndCompanions.Contains(LOSCollider.parentObj))
				{
					continue;
				}
			}

			// "Ignore" cases

			if (hitGo != go)
			{
				Debug.Log($"[LineOfSight.CanSeeGO] rejecting LOS check; gameobject {hitGo.name} is not the target");
				return false;
			}
			else
			{
				Debug.Log($"[LineOfSight.CanSeeGO] accepting LOS check; gameobject {hitGo.name} is the target");
				return true;
			}
		}


		return false;
	}

	// public bool CanSeeGO(GameObject go, float range, LayerMask lm)
	// {
	// 	// try finding LOSBubble first
	// 	RaycastHit2D LOSBubbleHit = Physics2D.Raycast(transform.position + 1.1f * transform.localScale.x * (go.transform.position - transform.position).normalized, (go.transform.position - transform.position) + (go.transform.position - transform.position) * transform.localScale.x, range, LOSColliderBubbles);
	// 	if (LOSBubbleHit.collider != null && LOSBubbleHit.collider.gameObject == go)
	// 	{
	// 		return true;
	// 	}

	// 	RaycastHit2D hit = Physics2D.Raycast(transform.position + 1.1f * transform.localScale.x * (go.transform.position - transform.position).normalized, (go.transform.position - transform.position) + (go.transform.position - transform.position) * transform.localScale.x, range, lm);
	// 	if (hit.collider != null && (hit.collider.gameObject.Equals(go) || hit.collider.gameObject.GetComponentInParent<DamageableObject>()))
	// 	{
	// 		return true;
	// 	}
	// 	return false;
	// }

	// public float DistanceUntilObject(Vector2 start, Vector2 dir, float range = Mathf.Infinity)
	// {
	// 	RaycastHit2D hit = Physics2D.Raycast(start, dir, range);
	// 	if (hit.collider != null)
	// 	{
	// 		return Vector2.Distance(start, hit.point);
	// 	}
	// 	return Mathf.Infinity;
	// }



}

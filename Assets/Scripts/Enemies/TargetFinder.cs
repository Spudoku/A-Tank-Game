using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


// look for possible targets that are not on the same team;
public class TargetFinder : MonoBehaviour
{
	public static LayerMask LOSColliderBubbles;

	public GameObject target;
	[SerializeField] private Team team;

	[SerializeField] private Team[] targetTeams;         // if empty, will target all objects with a different team

	[SerializeField] private bool requireLOS = false;

	// public LayerMask pathingLM;

	[SerializeField] private List<GameObject> possibleTargets = new();

	[SerializeField] private LineOfSight los;
	[SerializeField] private float sightRange = 20f;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		LOSColliderBubbles = LayerMask.GetMask("LineOfSightBubbles");

	}

	// Update is called once per frame
	void Update()
	{
		UpdateTargets();
		target = GetNearestTarget();
	}

	public void Initialize(LineOfSight los, float sightRange, bool requireLOS, Team team, Team[] targetTeams)
	{
		this.los = los;
		this.sightRange = sightRange;
		this.team = team;
		this.requireLOS = requireLOS;
		los.sightRange = this.sightRange;
		this.targetTeams = targetTeams;
	}

	private void UpdateTargets()
	{
		// if (requireLOS)
		// {
		List<GameObject> targetsToRemove = new();

		// cull invalid targets
		foreach (GameObject go in possibleTargets)
		{
			// if too far or null
			if (go == null || Vector2.Distance(go.transform.position, transform.position) > sightRange)
			{
				Debug.Log($"[TargetFinder.UpdateTargets] removed target because it was too far or was null");
				targetsToRemove.Add(go);
				continue;

			}

			DamageableObject DO = go.GetComponentInParent<DamageableObject>();
			if (DO == null)
			{
				targetsToRemove.Add(go);
				continue;
			}


			// if can't 'see' target
			if (requireLOS && !los.CanSeeGO(go, sightRange))
			{
				Debug.Log($"[TargetFinder.UpdateTargets] removed target {go.name} because there is no line of sight");
				targetsToRemove.Add(go);
				continue;
			}


			// at this point, go is not null and DO is not null, and go is visible


			// check team affiliation
			if (((targetTeams == null || targetTeams.Length > 0) && !targetTeams.Contains(DO.Team)) || DO.Team == team)
			{
				targetsToRemove.Add(go);
				Debug.Log($"[TargetFinder.UpdateTargets] removed target {go.name} because it is now on the same team as me");
			}






		}

		// remove targets marked in targetsToRemove
		foreach (GameObject target in targetsToRemove)
		{
			possibleTargets.Remove(target);
		}

		// add new possible targets within sight range
		Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, sightRange, LOSColliderBubbles);
		//  Debug.Log($"[TargetFinder.UpdateTargets] collider count: {colliders.Length}");
		foreach (Collider2D collider in colliders)
		{
			GameObject go = collider.gameObject;
			if (!go.TryGetComponent<LineOfSightCollider>(out var LOSCollider))
			{
				continue;
			}

			GameObject LOSColliderParent = LOSCollider.parentObj;
			DamageableObject LOSColliderDO = LOSCollider.parentDO;

			if (LOSColliderParent == null)
			{
				continue;
			}

			if (possibleTargets.Contains(LOSColliderParent))
			{
				Debug.Log($"[TargetFinder.UpdateTargets] did not add {LOSColliderParent.name} because it is already in possibleTargets");
				continue;
			}

			if (LOSColliderDO != null)
			{
				/*
					1. has a DO component
					2. is A. in the Target Teams list (if not null/empty), and B. on a different team
					3. is in line of sight (if required)
				*/
				bool isGoodTarget = true;

				if (LOSColliderDO == null)
				{
					Debug.Log($"[TargetFinder.UpdateTargets] did not add {go.name} because it ");
					isGoodTarget = false;
				}
				else if (LOSColliderDO.Team == team || (targetTeams != null && targetTeams.Length > 0 && !targetTeams.Contains(LOSColliderDO.Team)))
				{
					Debug.Log($"[TargetFinder.UpdateTargets] did not add {go.name} because it is on an invalid team:  DO.team: {LOSColliderDO.Team}");
					isGoodTarget = false;
				}
				else if (requireLOS && !los.CanSeeGO(go, sightRange))
				{
					Debug.Log($"[TargetFinder.UpdateTargets] did not add {go.name} because it can't be seen ");
					isGoodTarget = false;
				}




				if (isGoodTarget)
				{
					possibleTargets.Add(LOSColliderParent);
				}
			}





		}


	}

	private GameObject GetNearestTarget()
	{
		GameObject curTarget = target;

		if (possibleTargets.Count <= 0)
		{
			return null;
		}
		else if (target != null && !possibleTargets.Contains(target))
		{
			return null;
		}
		else
		{
			float curDistance = Mathf.Infinity;


			foreach (GameObject go in possibleTargets)
			{
				if (Vector2.Distance(transform.position, go.transform.position) < curDistance)
				{
					curDistance = Vector2.Distance(transform.position, go.transform.position);
					curTarget = go;
				}
			}
		}

		return curTarget;
	}




}

using System.Collections.Generic;
using UnityEngine;


// look for possible targets that are not on the same team;
public class TargetFinder : MonoBehaviour
{
    private DamageableObject.Team team;

    // public LayerMask pathingLM;
    public GameObject target;

    private HashSet<GameObject> possibleTargets = new HashSet<GameObject>();

    private LineOfSight los;
    private float sightRange;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        UpdateTargets();
    }

    public void Initialize(LineOfSight los, float sightRange, DamageableObject.Team team)
    {
        this.los = los;
        this.sightRange = sightRange;
        this.team = team;
    }

    private void UpdateTargets()
    {
        HashSet<GameObject> oldTargets = new(possibleTargets);

        // cull invalid targets
        foreach (GameObject go in oldTargets)
        {
            if (go == null || Vector2.Distance(go.transform.position, transform.position) > sightRange || !los.CanSeeGO(go, sightRange))
            {
                possibleTargets.Remove(go);
            }

            // if team changed
            if (go.TryGetComponent<DamageableObject>(out var DO) && DO.team == team)
            {
                possibleTargets.Remove(go);
            }
        }

        // add new possible targets
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, sightRange);
        foreach (Collider2D collider in colliders)
        {
            GameObject go = collider.gameObject;
            if (go.TryGetComponent<DamageableObject>(out var DO) && DO.team != team && los.CanSeeGO(go, sightRange))
            {
                possibleTargets.Add(go);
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

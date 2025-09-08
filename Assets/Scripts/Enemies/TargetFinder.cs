using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


// look for possible targets that are not on the same team;
public class TargetFinder : MonoBehaviour
{


    public GameObject target;
    [SerializeField] private DamageableObject.Team team;

    [SerializeField] private bool requireLOS = false;

    // public LayerMask pathingLM;

    [SerializeField] private HashSet<GameObject> possibleTargets = new HashSet<GameObject>();

    [SerializeField] private LineOfSight los;
    [SerializeField] private float sightRange = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        UpdateTargets();
        target = GetNearestTarget();
    }

    public void Initialize(LineOfSight los, float sightRange, bool requireLOS, DamageableObject.Team team)
    {
        this.los = los;
        this.sightRange = sightRange;
        this.team = team;
        this.requireLOS = requireLOS;
        los.sightRange = this.sightRange;
    }

    private void UpdateTargets()
    {
        if (requireLOS)
        {
            HashSet<GameObject> oldTargets = new(possibleTargets);

            // cull invalid targets
            foreach (GameObject go in oldTargets)
            {
                DamageableObject DO = go.GetComponentInParent<DamageableObject>();
                if (go == null || Vector2.Distance(go.transform.position, transform.position) > sightRange || !los.CanSeeGO(go, sightRange))
                {
                    possibleTargets.Remove(go);
                }

                // if team changed
                if ((go != null && DO != null && (DO.team == DamageableObject.Team.empty || DO.team == team)) || DO == null)
                {
                    possibleTargets.Remove(go);
                }
            }

            // add new possible targets
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, sightRange);
            //  Debug.Log($"[TargetFinder.UpdateTargets] collider count: {colliders.Length}");
            foreach (Collider2D collider in colliders)
            {
                GameObject go = collider.gameObject;
                DamageableObject DO = go.GetComponentInParent<DamageableObject>();
                if (los.CanSeeGO(go, sightRange) && DO != null && DO.team != team && DO.team != DamageableObject.Team.empty)
                {
                    possibleTargets.Add(go);
                }
            }
            // Debug.Log($"[TargetFinder.UpdateTargets] target count: {possibleTargets.Count}");
        }
        else
        {
            possibleTargets.Clear();
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, sightRange);
            //  Debug.Log($"[TargetFinder.UpdateTargets] collider count: {colliders.Length}");
            foreach (Collider2D collider in colliders)
            {
                GameObject go = collider.gameObject;
                DamageableObject DO = go.GetComponentInParent<DamageableObject>();
                if (DO != null && DO.team != team && DO.team != DamageableObject.Team.empty)
                {
                    possibleTargets.Add(go);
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

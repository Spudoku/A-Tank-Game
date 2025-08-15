using UnityEngine;

public class LineOfSight : MonoBehaviour
{
    public float fovCone;
    public float sightRange;

    public LayerMask layerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        layerMask = LayerMask.GetMask(new string[] { "Ground", "Default" });

    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool CanSeeGO(GameObject go, float range)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + 1.1f * transform.localScale.x * (go.transform.position - transform.position).normalized, (go.transform.position - transform.position) + (go.transform.position - transform.position) * transform.localScale.x, range, layerMask);
        Debug.DrawLine(transform.position, hit.point, Color.blue, 5f);
        Debug.Log($"[LineOfSight.CanSeeGO] trying to look at {go} at range {range}; hit.position is {hit.point}");
        if (hit.collider != null && hit.collider.gameObject.Equals(go))
        {
            return true;
        }
        return false;
    }

    public bool CanSeeGO(GameObject go, float range, LayerMask lm)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + 1.1f * transform.localScale.x * (go.transform.position - transform.position).normalized, (go.transform.position - transform.position) + (go.transform.position - transform.position) * transform.localScale.x, range, lm);
        if (hit.collider != null && hit.collider.gameObject.Equals(go))
        {
            return true;
        }
        return false;
    }

}
